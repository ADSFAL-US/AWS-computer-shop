using System.Drawing;

namespace ElectronCash.Client.Theming;

/// <summary>
/// Кэш готовых отрисованных скруглений (заливка и/или обводка).
///
/// В реальном интерфейсе размеров и цветов скруглений немного (кнопки, поля,
/// карточки, чипы — несколько десятков сочетаний), поэтому дорогая
/// суперсэмплированная отрисовка выполняется один раз, а дальше — только
/// быстрое копирование готового Bitmap 1:1. Кэш ограничен LRU, чтобы память
/// не росла бесконечно.
/// </summary>
internal static class ShapeCache
{
    /// <summary>Предел числа записей (0 — без ограничения).</summary>
    private const int MaxEntries = 256;

    private readonly record struct Key(
        int W, int H, int Radius, int Fill, int Border, int ThickX10);

    private sealed record Entry(Bitmap Bitmap, long Stamp);

    private static readonly Dictionary<Key, Entry> Cache = new();
    private static readonly object Lock = new();
    private static long _tick;

    /// <summary>
    /// Возвращает (из кэша или создаёт) Bitmap w×h со скруглённым
    /// прямоугольником. <paramref name="build"/> вызывается при промахе.
    /// </summary>
    public static Bitmap Get(int w, int h, int radius, Color fill, Color border,
        float thickness, Func<Bitmap> build)
    {
        var key = new Key(w, h, radius, fill.ToArgb(), border.ToArgb(),
            (int)Math.Round(thickness * 10f));

        lock (Lock)
        {
            if (Cache.TryGetValue(key, out var e))
            {
                e = e with { Stamp = ++_tick };
                Cache[key] = e;
                return e.Bitmap;
            }
        }

        var bmp = build();

        lock (Lock)
        {
            if (MaxEntries > 0 && Cache.Count >= MaxEntries)
            {
                var oldest = Cache.MinBy(kv => kv.Value.Stamp);
                if (oldest.Value != null)
                {
                    oldest.Value.Bitmap.Dispose();
                    Cache.Remove(oldest.Key);
                }
            }
            Cache[key] = new Entry(bmp, ++_tick);
        }
        return bmp;
    }
}

/// <summary>
/// Кэш теней: тень зависит только от размера блока и параметров размытия.
/// </summary>
internal static class ShadowCache
{
    private const int MaxEntries = 64;

    public readonly record struct Key(int W, int H, int OffsetY, int Blur);

    private static readonly Dictionary<Key, Bitmap> Cache = new();
    private static readonly object Lock = new();

    public static Key MakeKey(Rectangle rect, int offsetY, int blur) =>
        new(rect.Width, rect.Height, offsetY, blur);

    public static bool TryGet(Key key, out Bitmap bmp)
    {
        lock (Lock)
            return Cache.TryGetValue(key, out bmp!);
    }

    public static void Set(Key key, Bitmap bmp)
    {
        lock (Lock)
        {
            if (Cache.Count >= MaxEntries)
            {
                foreach (var b in Cache.Values) b.Dispose();
                Cache.Clear();
            }
            Cache[key] = bmp;
        }
    }
}

/// <summary>
/// Кэш обрезанных по скруглению картинок (товары). Ключ — идентичность
/// изображения, размер и параметры; LRU с ограничением.
/// </summary>
internal static class ImageCache
{
    private const int MaxEntries = 96;

    private sealed record Entry(Bitmap Bitmap, long Stamp);

    private readonly record struct Key(IntPtr Image, int W, int H, int Radius, int Bg, bool Cover);

    private static readonly Dictionary<Key, Entry> Cache = new();
    private static readonly object Lock = new();
    private static long _tick;

    public static Bitmap Get(Image? image, int w, int h, int radius, Color background, bool cover)
    {
        IntPtr id = image == null ? IntPtr.Zero : (IntPtr)System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(image);
        var key = new Key(id, w, h, radius, background.ToArgb(), cover);

        lock (Lock)
        {
            if (Cache.TryGetValue(key, out var e))
            {
                e = e with { Stamp = ++_tick };
                Cache[key] = e;
                return e.Bitmap;
            }
        }

        var built = Build(image, w, h, radius, background, cover);

        lock (Lock)
        {
            if (Cache.Count >= MaxEntries)
            {
                var oldest = Cache.MinBy(kv => kv.Value.Stamp);
                if (oldest.Value != null)
                {
                    oldest.Value.Bitmap.Dispose();
                    Cache.Remove(oldest.Key);
                }
            }
            Cache[key] = new Entry(built, ++_tick);
        }
        return built;
    }

    private static Bitmap Build(Image? image, int w, int h, int radius, Color background, bool cover)
    {
        // Полная суперсэмплированная отрисовка: фон + картинка под скруглением.
        return SmoothRenderer.Render(w, h, g =>
        {
            using (var bg = new SolidBrush(background))
            using (var bgPath = Theme.RoundedRectFill(0, 0, w, h, radius))
                g.FillPath(bg, bgPath);

            if (image == null) return;

            float scale = cover
                ? Math.Max(w / (float)image.Width, h / (float)image.Height)
                : Math.Min(w / (float)image.Width, h / (float)image.Height);
            int dw = Math.Max(1, (int)(image.Width * scale));
            int dh = Math.Max(1, (int)(image.Height * scale));
            int x = (w - dw) / 2;
            int y = (h - dh) / 2;

            var state = g.Save();
            using (var clip = Theme.RoundedRectFill(0, 0, w, h, radius))
                g.SetClip(clip);
            g.DrawImage(image, new Rectangle(x, y, dw, dh));
            g.Restore(state);
        });
    }
}