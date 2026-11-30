using System.Drawing;
using System.Drawing.Drawing2D;

namespace ElectronCash.Client.Theming;

/// <summary>
/// Рисует иконки векторно (GDI+), а не шрифтом.
/// Шрифт "Segoe MDL2 Assets" есть только в Windows; под Wine/Linux он
/// подменяется на Noto Sans, где PUA-глифов нет, и вместо иконок появляются
/// квадратики.
///
/// Источник графики — открытый набор <see href="https://lucide.dev">Lucide</see>
/// (лицензия ISC), см. <see cref="LucideIcons"/>.
///
/// Сглаживание делается через <see cref="SmoothRenderer"/>: под Wine GDI+
/// не сглаживает ни контуры, ни изображения при масштабировании.
///
/// API совместим со старыми строками MDL2: передавайте те же "\uE8BB" и т.п.
/// Можно также передавать имя иконки Lucide напрямую: "search", "shopping-cart".
/// </summary>
public static class IconPainter
{
    private const float DesignSize = 24f;
    private const float DefaultStroke = 1.8f;

    private static readonly Dictionary<CacheKey, Bitmap> Cache = new();
    private static readonly object CacheLock = new();

    /// <summary>Предел кэша. Достаточно велик, чтобы вместить весь прогретый набор.</summary>
    private const int MaxCacheEntries = 2048;

    /// <summary>Есть ли для этой строки векторная иконка.</summary>
    public static bool HasIcon(string? icon) => LucideIcons.Resolve(icon) != null;

    /// <summary>
    /// Заранее отрисовывает иконку в кэш (для прогрева при старте). Цвет —
    /// как в интерфейсе; размер и толщина — типичные.
    /// </summary>
    public static void Prerender(string icon, int size, Color color, float strokeWidth = DefaultStroke)
    {
        if (size <= 0 || !HasIcon(icon)) return;
        int strokeKey = (int)Math.Round(strokeWidth * 100f);
        GetRendered(icon, color, size, strokeKey);
    }

    /// <summary>Все имена иконок набора (для прогрева).</summary>
    public static IEnumerable<string> AllIconNames => LucideIcons.Names;

    /// <summary>Рисует иконку, вписанную в прямоугольник.</summary>
    public static void Draw(Graphics g, string? icon, RectangleF rect, Color color, float strokeWidth = DefaultStroke)
    {
        var shapes = LucideIcons.Resolve(icon);
        if (shapes == null) return;

        float px = Math.Min(rect.Width, rect.Height);
        if (px <= 0f) return;

        int target = Math.Max(1, (int)Math.Round(px));
        int strokeKey = (int)Math.Round(strokeWidth * 100f);

        var bitmap = GetRendered(icon!, color, target, strokeKey);
        if (bitmap == null) return;

        float ox = rect.X + (rect.Width - target) / 2f;
        float oy = rect.Y + (rect.Height - target) / 2f;
        SmoothRenderer.Blit(g, bitmap, (int)Math.Round(ox), (int)Math.Round(oy));
    }

    /// <summary>Рисует иконку, вписанную в прямоугольник.</summary>
    public static void Draw(Graphics g, string? icon, Rectangle rect, Color color, float strokeWidth = DefaultStroke)
        => Draw(g, icon, (RectangleF)rect, color, strokeWidth);

    private readonly record struct CacheKey(string Icon, int Argb, int Size, int Stroke);

    private static Bitmap? GetRendered(string icon, Color color, int target, int strokeKey)
    {
        var key = new CacheKey(icon, color.ToArgb(), target, strokeKey);

        lock (CacheLock)
        {
            if (Cache.TryGetValue(key, out var cached))
                return cached;
        }

        var bmp = RenderAntialiased(icon, color, target, strokeKey / 100f);
        if (bmp == null) return null;

        lock (CacheLock)
        {
            if (Cache.Count >= MaxCacheEntries)
            {
                foreach (var old in Cache.Values)
                    old.Dispose();
                Cache.Clear();
            }
            Cache[key] = bmp;
        }
        return bmp;
    }

    /// <summary>
    /// Рисует иконку крупно и усредняет пиксели вниз — это и даёт сглаживание,
    /// не зависящее от возможностей GDI+ в Wine.
    /// </summary>
    private static Bitmap? RenderAntialiased(string icon, Color color, int target, float strokeWidth)
    {
        if (target <= 0) return null;

        return SmoothRenderer.Render(target, target, g =>
        {
            float scale = target / DesignSize;
            var state = g.Save();
            try
            {
                g.ScaleTransform(scale, scale);

                using var pen = new Pen(color, strokeWidth)
                {
                    StartCap = LineCap.Round,
                    EndCap = LineCap.Round,
                    LineJoin = LineJoin.Round
                };
                using var brush = new SolidBrush(color);

                var shapes = LucideIcons.Resolve(icon);
                if (shapes == null) return;
                foreach (var shape in shapes)
                    shape.Draw(g, pen, brush);
            }
            finally
            {
                g.Restore(state);
            }
        });
    }
}