using System.Drawing;
using System.Drawing.Drawing2D;

namespace ElectronCash.Client.Theming;

/// <summary>
/// Быстрая отрисовка скруглённых прямоугольников со сглаженными углами.
///
/// Раньше скругление рисовалось суперсэмплингом ВСЕГО прямоугольника
/// (например, плитка 240×320 → буфер 960×1280), хотя сглаживание нужно только
/// на четырёх углах: прямые края GDI рисует и так идеально. Это было в сотни
/// раз дороже необходимого.
///
/// Здесь: тело заливается обычным <c>FillRectangle</c> (быстро), а на углы
/// кладутся готовые маленькие (radius×radius) сглаженные тайлы из кэша.
/// Стоимость не зависит от размера фигуры — только от радиуса.
/// </summary>
internal static class RoundedPainter
{
    private enum Kind { Fill, Border, Mask }

    private readonly record struct Key(int Radius, int Argb, int ThickX10, Kind Kind);

    /// <summary>4 угловых тайла: TL, TR, BL, BR.</summary>
    private sealed class Corners
    {
        public required Bitmap TL, TR, BL, BR;
        public int Radius;
    }

    private static readonly Dictionary<Key, Corners> Cache = new();
    private static readonly object Lock = new();
    private const int MaxEntries = 512;

    /// <summary>Заливает скруглённый прямоугольник (прямые края + сглаженные углы).</summary>
    public static void Fill(Graphics g, Rectangle rect, int radius, Color color)
    {
        if (rect.Width <= 0 || rect.Height <= 0) return;
        radius = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
        if (radius == 0)
        {
            FillCrisp(g, rect, color);
            return;
        }

        // Тело: средняя полоса на всю ширину + верхняя/нижняя между углами.
        // Прямые рёбра рисуем БЕЗ сглаживания: при AntiAlias GDI+ смещает край
        // на полпикселя, и соседние заливки дают тёмный шов (эффект 9-patch).
        var state = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.None;
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, rect.X, rect.Y + radius, rect.Width, rect.Height - 2 * radius);
            g.FillRectangle(brush, rect.X + radius, rect.Y, rect.Width - 2 * radius, radius);
            g.FillRectangle(brush, rect.X + radius, rect.Y + rect.Height - radius, rect.Width - 2 * radius, radius);
        }
        finally
        {
            g.Restore(state);
        }

        var c = GetCorners(radius, color, 0f, Kind.Fill);
        BlitCorners(g, rect, c);
    }

    /// <summary>Заливка прямоугольника без сглаживания — края остаются чёткими.</summary>
    public static void FillCrisp(Graphics g, Rectangle rect, Color color)
    {
        if (rect.Width <= 0 || rect.Height <= 0) return;
        var state = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.None;
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, rect);
        }
        finally
        {
            g.Restore(state);
        }
    }

    /// <summary>Обводит скруглённый прямоугольник (прямые рёбра + сглаженные дуги).</summary>
    public static void Border(Graphics g, Rectangle rect, int radius, Color color, float thickness)
    {
        if (rect.Width <= 0 || rect.Height <= 0) return;
        radius = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
        if (radius == 0)
        {
            BorderCrisp(g, rect, color, thickness);
            return;
        }

        // Прямые рёбра — обычный GDI без сглаживания: чёткие и без швов.
        var state = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.None;
            using var pen = new Pen(color, thickness);
            float half = thickness / 2f;
            g.DrawLine(pen, rect.X + radius, rect.Y + half, rect.X + rect.Width - radius, rect.Y + half);
            g.DrawLine(pen, rect.X + radius, rect.Y + rect.Height - half, rect.X + rect.Width - radius, rect.Y + rect.Height - half);
            g.DrawLine(pen, rect.X + half, rect.Y + radius, rect.X + half, rect.Y + rect.Height - radius);
            g.DrawLine(pen, rect.X + rect.Width - half, rect.Y + radius, rect.X + rect.Width - half, rect.Y + rect.Height - radius);
        }
        finally
        {
            g.Restore(state);
        }

        var c = GetCorners(radius, color, thickness, Kind.Border);
        BlitCorners(g, rect, c);
    }

    /// <summary>Обводка прямоугольника без сглаживания — чёткие рёбра.</summary>
    public static void BorderCrisp(Graphics g, Rectangle rect, Color color, float thickness)
    {
        if (rect.Width <= 0 || rect.Height <= 0) return;
        var state = g.Save();
        try
        {
            g.SmoothingMode = SmoothingMode.None;
            g.PixelOffsetMode = PixelOffsetMode.None;
            using var pen = new Pen(color, thickness);
            g.DrawRectangle(pen, rect.X, rect.Y, rect.Width - 1, rect.Height - 1);
        }
        finally
        {
            g.Restore(state);
        }
    }

    /// <summary>
    /// Закрывает углы прямоугольника под скругление цветом фона — используется,
    /// чтобы «обогнуть» уже нарисованное изображение (без дорогого суперсэмплинга).
    /// </summary>
    public static void MaskCorners(Graphics g, Rectangle rect, int radius, Color background)
    {
        if (rect.Width <= 0 || rect.Height <= 0) return;
        radius = Math.Max(0, Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2));
        if (radius == 0) return;

        var c = GetCorners(radius, background, 0f, Kind.Mask);
        BlitCorners(g, rect, c);
    }

    private static void BlitCorners(Graphics g, Rectangle rect, Corners c)
    {
        int r = c.Radius;
        int right = rect.Right - r;
        int bottom = rect.Bottom - r;
        SmoothRenderer.Blit(g, c.TL, rect.X, rect.Y);
        SmoothRenderer.Blit(g, c.TR, right, rect.Y);
        SmoothRenderer.Blit(g, c.BL, rect.X, bottom);
        SmoothRenderer.Blit(g, c.BR, right, bottom);
    }

    private static Corners GetCorners(int radius, Color color, float thickness, Kind kind)
    {
        var key = new Key(radius, color.ToArgb(), (int)Math.Round(thickness * 10f), kind);
        lock (Lock)
        {
            if (Cache.TryGetValue(key, out var c))
                return c;
        }

        var built = Build(radius, color, thickness, kind);

        lock (Lock)
        {
            if (Cache.Count >= MaxEntries)
            {
                foreach (var e in Cache.Values)
                {
                    e.TL.Dispose(); e.TR.Dispose(); e.BL.Dispose(); e.BR.Dispose();
                }
                Cache.Clear();
            }
            Cache[key] = built;
        }
        return built;
    }

    private static Corners Build(int radius, Color color, float thickness, Kind kind)
    {
        int r = Math.Max(1, radius);
        var tl = RenderCorner(r, color, thickness, kind);

        var tr = (Bitmap)tl.Clone();
        tr.RotateFlip(RotateFlipType.RotateNoneFlipX);

        var bl = (Bitmap)tl.Clone();
        bl.RotateFlip(RotateFlipType.RotateNoneFlipY);

        var br = (Bitmap)tl.Clone();
        br.RotateFlip(RotateFlipType.Rotate180FlipNone);

        return new Corners { TL = tl, TR = tr, BL = bl, BR = br, Radius = r };
    }

    /// <summary>Верхний-левый угловой тайл r×r.</summary>
    private static Bitmap RenderCorner(int r, Color color, float thickness, Kind kind)
    {
        return SmoothRenderer.Render(r, r, g =>
        {
            switch (kind)
            {
                case Kind.Fill:
                {
                    // Четверть круга с центром в (r, r): дуга от (0,r) к (r,0).
                    using var path = new GraphicsPath();
                    path.AddArc(0, 0, 2f * r, 2f * r, 180, 90);
                    path.AddLine(r, 0, r, r);
                    path.AddLine(r, r, 0, r);
                    path.CloseFigure();
                    using var brush = new SolidBrush(color);
                    g.FillPath(brush, path);
                    break;
                }
                case Kind.Border:
                {
                    using var pen = new Pen(color, thickness) { StartCap = LineCap.Flat, EndCap = LineCap.Flat };
                    g.DrawArc(pen, 0, 0, 2f * r, 2f * r, 180, 90);
                    break;
                }
                case Kind.Mask:
                {
                    // Область вне четверти круга (в пределах r×r) — закрашиваем фоном.
                    using var path = new GraphicsPath(FillMode.Alternate);
                    path.AddRectangle(new RectangleF(0, 0, r, r));
                    path.AddArc(0, 0, 2f * r, 2f * r, 180, 90);
                    path.AddLine(r, 0, r, r);
                    path.AddLine(r, r, 0, r);
                    path.CloseFigure();
                    using var brush = new SolidBrush(color);
                    g.FillPath(brush, path);
                    break;
                }
            }
        });
    }
}