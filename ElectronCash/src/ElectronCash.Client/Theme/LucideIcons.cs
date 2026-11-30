using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;

namespace ElectronCash.Client.Theming;

/// <summary>
/// Иконки из открытого набора <see href="https://lucide.dev">Lucide</see> (лицензия ISC).
///
/// Данные — оригинальные SVG-описания Lucide (viewBox 24×24, обводка 2 px,
/// скруглённые концы и стыки). Они разбираются в <see cref="GraphicsPath"/>
/// при первом обращении и дальше рисуются через GDI+.
///
/// Иконку можно запросить по имени Lucide ("search", "shopping-cart") либо
/// по старому коду Segoe MDL2 Assets ("\uE721") — оба варианта поддерживаются.
/// </summary>
internal static class LucideIcons
{
    private static readonly Dictionary<string, IconShape[]> Registry = BuildRegistry();

    /// <summary>Все известные имена иконок (для прогрева кэша).</summary>
    public static IEnumerable<string> Names => Registry.Keys;

    /// <summary>Возвращает фигуры иконки по имени Lucide или по коду MDL2.</summary>
    public static IconShape[]? Resolve(string? icon)
    {
        if (string.IsNullOrEmpty(icon)) return null;
        if (Registry.TryGetValue(icon, out var direct)) return direct;

        // Совместимость со старыми строками Segoe MDL2 Assets.
        var name = icon switch
        {
            "\uE8BB" or "\uE711" => "x",
            "\uE921" or "\uE738" => "minus",
            "\uE922" => "square",
            "\uE923" => "copy",
            "\uE70D" => "chevron-down",
            "\uE890" => "eye",
            "\uE891" => "eye-off",
            "\uE73E" => "check",
            "\uE946" => "info",
            "\uE7BA" => "triangle-alert",
            "\uE716" => "user",
            "\uE72E" => "lock",
            "\uE765" => "pin",
            "\uE70F" => "pencil",
            "\uE74B" => "log-out",
            "\uE72C" => "shield-check",
            "\uE7BF" => "shopping-cart",
            "\uE8E5" => "folder",
            "\uE71B" => "link",
            "\uE74D" => "trash-2",
            "\uE74E" => "save",
            "\uEB9F" => "image",
            "\uE7C3" => "tag",
            "\uE70B" => "file-text",
            "\uE7B8" => "package",
            "\uE8EC" => "barcode",
            "\uE8C7" => "circle-dollar-sign",
            "\uE943" => "code",
            "\uE896" => "download",
            "\uE710" => "plus",
            "\uE721" => "search",
            _ => null
        };

        return name != null && Registry.TryGetValue(name, out var mapped) ? mapped : null;
    }

    private static Dictionary<string, IconShape[]> BuildRegistry()
    {
        var d = new Dictionary<string, IconShape[]>(StringComparer.OrdinalIgnoreCase);

        // ---------- окно / навигация ----------
        d["x"] = new IconShape[] { new PathShape("M18 6 6 18"), new PathShape("m6 6 12 12") };
        d["minus"] = new IconShape[] { new PathShape("M5 12h14") };
        d["plus"] = new IconShape[] { new PathShape("M5 12h14"), new PathShape("M12 5v14") };
        d["square"] = new IconShape[] { new RectShape(3, 3, 18, 18, 2, 2) };
        d["copy"] = new IconShape[]
        {
            new RectShape(8, 8, 14, 14, 2, 2),
            new PathShape("M4 16c-1.1 0-2-.9-2-2V4c0-1.1.9-2 2-2h10c1.1 0 2 .9 2 2")
        };
        d["chevron-down"] = new IconShape[] { new PathShape("m6 9 6 6 6-6") };

        // ---------- статусы ----------
        d["check"] = new IconShape[] { new PathShape("M20 6 9 17l-5-5") };
        d["info"] = new IconShape[]
        {
            new CircleShape(12, 12, 10),
            new PathShape("M12 16v-4"),
            new PathShape("M12 8h.01")
        };
        d["triangle-alert"] = new IconShape[]
        {
            new PathShape("m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3"),
            new PathShape("M12 9v4"),
            new PathShape("M12 17h.01")
        };

        // ---------- пользователь / доступ ----------
        d["user"] = new IconShape[]
        {
            new PathShape("M19 21v-2a4 4 0 0 0-4-4H9a4 4 0 0 0-4 4v2"),
            new CircleShape(12, 7, 4)
        };
        d["lock"] = new IconShape[]
        {
            new RectShape(3, 11, 18, 11, 2, 2),
            new PathShape("M7 11V7a5 5 0 0 1 10 0v4")
        };
        d["pin"] = new IconShape[]
        {
            new PathShape("M12 17v5"),
            new PathShape("M9 10.76a2 2 0 0 1-1.11 1.79l-1.78.9A2 2 0 0 0 5 15.24V16a1 1 0 0 0 1 1h12a1 1 0 0 0 1-1v-.76a2 2 0 0 0-1.11-1.79l-1.78-.9A2 2 0 0 1 15 10.76V7a1 1 0 0 1 1-1 2 2 0 0 0 0-4H8a2 2 0 0 0 0 4 1 1 0 0 1 1 1z")
        };
        d["pencil"] = new IconShape[]
        {
            new PathShape("M21.174 6.812a1 1 0 0 0-3.986-3.987L3.842 16.174a2 2 0 0 0-.5.83l-1.321 4.352a.5.5 0 0 0 .623.622l4.353-1.32a2 2 0 0 0 .83-.497z"),
            new PathShape("m15 5 4 4")
        };
        d["log-out"] = new IconShape[]
        {
            new PathShape("m16 17 5-5-5-5"),
            new PathShape("M21 12H9"),
            new PathShape("M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4")
        };
        d["shield-check"] = new IconShape[]
        {
            new PathShape("M20 13c0 5-3.5 7.5-7.66 8.95a1 1 0 0 1-.67-.01C7.5 20.5 4 18 4 13V6a1 1 0 0 1 1-1c2 0 4.5-1.2 6.24-2.72a1.17 1.17 0 0 1 1.52 0C14.51 3.81 17 5 19 5a1 1 0 0 1 1 1z"),
            new PathShape("m9 12 2 2 4-4")
        };
        d["eye"] = new IconShape[]
        {
            new PathShape("M2.062 12.348a1 1 0 0 1 0-.696 10.75 10.75 0 0 1 19.876 0 1 1 0 0 1 0 .696 10.75 10.75 0 0 1-19.876 0"),
            new CircleShape(12, 12, 3)
        };
        d["eye-off"] = new IconShape[]
        {
            new PathShape("M10.733 5.076a10.744 10.744 0 0 1 11.205 6.575 1 1 0 0 1 0 .696 10.747 10.747 0 0 1-1.444 2.49"),
            new PathShape("M14.084 14.158a3 3 0 0 1-4.242-4.242"),
            new PathShape("M17.479 17.499a10.75 10.75 0 0 1-15.417-5.151 1 1 0 0 1 0-.696 10.75 10.75 0 0 1 4.446-5.143"),
            new PathShape("m2 2 20 20")
        };

        // ---------- каталог / товары ----------
        d["shopping-cart"] = new IconShape[]
        {
            new PathShape("m2.05 2.05 1.099-.028a1 1 0 0 1 1.008.815l2.69 14.347A1 1 0 0 0 7.83 18H18"),
            new PathShape("M4.563 5h16.435a1 1 0 0 1 .981 1.204l-1.026 6.226A2 2 0 0 1 18.962 14H6.25"),
            new CircleShape(18, 20, 2),
            new CircleShape(8, 20, 2)
        };
        d["folder"] = new IconShape[]
        {
            new PathShape("M20 20a2 2 0 0 0 2-2V8a2 2 0 0 0-2-2h-7.9a2 2 0 0 1-1.69-.9L9.6 3.9A2 2 0 0 0 7.93 3H4a2 2 0 0 0-2 2v13a2 2 0 0 0 2 2Z")
        };
        d["link"] = new IconShape[]
        {
            new PathShape("M10 13a5 5 0 0 0 7.54.54l3-3a5 5 0 0 0-7.07-7.07l-1.72 1.71"),
            new PathShape("M14 11a5 5 0 0 0-7.54-.54l-3 3a5 5 0 0 0 7.07 7.07l1.71-1.71")
        };
        d["trash-2"] = new IconShape[]
        {
            new PathShape("M10 11v6"),
            new PathShape("M14 11v6"),
            new PathShape("M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6"),
            new PathShape("M3 6h18"),
            new PathShape("M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2")
        };
        d["save"] = new IconShape[]
        {
            new PathShape("M15.2 3a2 2 0 0 1 1.4.6l3.8 3.8a2 2 0 0 1 .6 1.4V19a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2z"),
            new PathShape("M17 21v-7a1 1 0 0 0-1-1H8a1 1 0 0 0-1 1v7"),
            new PathShape("M7 3v4a1 1 0 0 0 1 1h7")
        };
        d["image"] = new IconShape[]
        {
            new RectShape(3, 3, 18, 18, 2, 2),
            new CircleShape(9, 9, 2),
            new PathShape("m21 15-3.086-3.086a2 2 0 0 0-2.828 0L6 21")
        };
        d["tag"] = new IconShape[]
        {
            new PathShape("M12.586 2.586A2 2 0 0 0 11.172 2H4a2 2 0 0 0-2 2v7.172a2 2 0 0 0 .586 1.414l8.704 8.704a2.426 2.426 0 0 0 3.42 0l6.58-6.58a2.426 2.426 0 0 0 0-3.42z"),
            new CircleShape(7.5f, 7.5f, 0.5f, true)
        };
        d["file-text"] = new IconShape[]
        {
            new PathShape("M6 22a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h8a2.4 2.4 0 0 1 1.704.706l3.588 3.588A2.4 2.4 0 0 1 20 8v12a2 2 0 0 1-2 2z"),
            new PathShape("M14 2v5a1 1 0 0 0 1 1h5"),
            new PathShape("M10 9H8"),
            new PathShape("M16 13H8"),
            new PathShape("M16 17H8")
        };
        d["package"] = new IconShape[]
        {
            new PathShape("M11 21.73a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73z"),
            new PathShape("M12 22V12"),
            new PolylineShape(3.29f, 7f, 12f, 12f, 20.71f, 7f),
            new PathShape("m7.5 4.27 9 5.15")
        };
        d["barcode"] = new IconShape[]
        {
            new PathShape("M3 5v14"),
            new PathShape("M8 5v14"),
            new PathShape("M12 5v14"),
            new PathShape("M17 5v14"),
            new PathShape("M21 5v14")
        };
        d["circle-dollar-sign"] = new IconShape[]
        {
            new CircleShape(12, 12, 10),
            new PathShape("M16 8h-6a2 2 0 1 0 0 4h4a2 2 0 1 1 0 4H8"),
            new PathShape("M12 18V6")
        };
        d["code"] = new IconShape[]
        {
            new PathShape("m16 18 6-6-6-6"),
            new PathShape("m8 6-6 6 6 6")
        };
        d["download"] = new IconShape[]
        {
            new PathShape("M12 15V3"),
            new PathShape("M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4"),
            new PathShape("m7 10 5 5 5-5")
        };
        d["search"] = new IconShape[]
        {
            new PathShape("m21 21-4.34-4.34"),
            new CircleShape(11, 11, 8)
        };

        return d;
    }
}

/// <summary>Одна фигура иконки Lucide.</summary>
internal abstract class IconShape
{
    public abstract void Draw(Graphics g, Pen pen, Brush brush);
}

/// <summary>Фигура из SVG-атрибута <c>d</c>.</summary>
internal sealed class PathShape : IconShape
{
    private readonly GraphicsPath _path;
    private readonly List<PointF> _dots;

    public PathShape(string d)
    {
        _dots = new List<PointF>();
        _path = SvgPath.Parse(d, _dots);
    }

    public override void Draw(Graphics g, Pen pen, Brush brush)
    {
        g.DrawPath(pen, _path);

        // SVG рисует вырожденные отрезки ("M12 8h.01") как точки
        // благодаря stroke-linecap="round". В GDI+ такой отрезок невидим,
        // поэтому дорисовываем точку вручную.
        if (_dots.Count == 0) return;
        float r = pen.Width * 0.5f;
        foreach (var dot in _dots)
            g.FillEllipse(brush, dot.X - r, dot.Y - r, r * 2f, r * 2f);
    }
}

/// <summary>Элемент <c>&lt;circle&gt;</c>.</summary>
internal sealed class CircleShape : IconShape
{
    private readonly float _cx, _cy, _r;
    private readonly bool _filled;

    public CircleShape(float cx, float cy, float r, bool filled = false)
    {
        _cx = cx;
        _cy = cy;
        _r = r;
        _filled = filled;
    }

    public override void Draw(Graphics g, Pen pen, Brush brush)
    {
        var rect = new RectangleF(_cx - _r, _cy - _r, _r * 2f, _r * 2f);
        if (_filled) g.FillEllipse(brush, rect);
        else g.DrawEllipse(pen, rect);
    }
}

/// <summary>Элемент <c>&lt;rect&gt;</c> (при необходимости со скруглением).</summary>
internal sealed class RectShape : IconShape
{
    private readonly float _x, _y, _w, _h, _rx, _ry;

    public RectShape(float x, float y, float w, float h, float rx = 0f, float ry = 0f)
    {
        _x = x;
        _y = y;
        _w = w;
        _h = h;
        _rx = rx;
        _ry = ry;
    }

    public override void Draw(Graphics g, Pen pen, Brush brush)
    {
        if (_rx <= 0f && _ry <= 0f)
        {
            g.DrawRectangle(pen, _x, _y, _w, _h);
            return;
        }

        float r = Math.Min(Math.Max(_rx, _ry), Math.Min(_w, _h) / 2f);
        using var path = RoundedRect(_x, _y, _w, _h, r);
        g.DrawPath(pen, path);
    }

    private static GraphicsPath RoundedRect(float x, float y, float w, float h, float r)
    {
        var path = new GraphicsPath();
        float d = r * 2f;
        path.AddArc(x, y, d, d, 180, 90);
        path.AddArc(x + w - d, y, d, d, 270, 90);
        path.AddArc(x + w - d, y + h - d, d, d, 0, 90);
        path.AddArc(x, y + h - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

/// <summary>Элемент <c>&lt;polyline&gt;</c>.</summary>
internal sealed class PolylineShape : IconShape
{
    private readonly PointF[] _points;

    public PolylineShape(params float[] xy)
    {
        _points = new PointF[xy.Length / 2];
        for (int i = 0; i < _points.Length; i++)
            _points[i] = new PointF(xy[i * 2], xy[i * 2 + 1]);
    }

    public override void Draw(Graphics g, Pen pen, Brush brush) => g.DrawLines(pen, _points);
}

/// <summary>
/// Минимальный разборщик SVG-путей: поддерживает все команды
/// (M L H V C S Q T A Z, абсолютные и относительные).
/// </summary>
internal static class SvgPath
{
    public static GraphicsPath Parse(string d, List<PointF>? dots = null)
    {
        var path = new GraphicsPath();
        var r = new Reader(d);

        float cx = 0f, cy = 0f;   // текущая точка
        float sx = 0f, sy = 0f;   // начало подпути
        float lcx = 0f, lcy = 0f; // последняя контрольная точка кубической кривой
        float lqx = 0f, lqy = 0f; // последняя контрольная точка квадратичной кривой
        char prev = '\0';
        char? cmd = null;

        while (true)
        {
            char? peek = r.PeekCommand();
            if (peek.HasValue) cmd = r.ReadCommand();
            else if (cmd == null) break;

            char c = cmd!.Value;
            bool rel = char.IsLower(c);
            char u = char.ToUpperInvariant(c);

            switch (u)
            {
                case 'M':
                {
                    if (!r.TryNumber(out float x) || !r.TryNumber(out float y)) return path;
                    if (rel) { x += cx; y += cy; }
                    cx = x; cy = y; sx = x; sy = y;
                    path.StartFigure();
                    cmd = rel ? 'l' : 'L'; // последующие пары — это lineto
                    prev = 'M';
                    break;
                }

                case 'L':
                {
                    if (!r.TryNumber(out float x) || !r.TryNumber(out float y)) return path;
                    if (rel) { x += cx; y += cy; }
                    AddLine(path, dots, ref cx, ref cy, x, y);
                    prev = 'L';
                    break;
                }

                case 'H':
                {
                    if (!r.TryNumber(out float x)) return path;
                    if (rel) x += cx;
                    AddLine(path, dots, ref cx, ref cy, x, cy);
                    prev = 'H';
                    break;
                }

                case 'V':
                {
                    if (!r.TryNumber(out float y)) return path;
                    if (rel) y += cy;
                    AddLine(path, dots, ref cx, ref cy, cx, y);
                    prev = 'V';
                    break;
                }

                case 'C':
                {
                    if (!r.TryNumber(out float x1) || !r.TryNumber(out float y1) ||
                        !r.TryNumber(out float x2) || !r.TryNumber(out float y2) ||
                        !r.TryNumber(out float x) || !r.TryNumber(out float y)) return path;
                    if (rel) { x1 += cx; y1 += cy; x2 += cx; y2 += cy; x += cx; y += cy; }
                    path.AddBezier(cx, cy, x1, y1, x2, y2, x, y);
                    lcx = x2; lcy = y2;
                    cx = x; cy = y;
                    prev = 'C';
                    break;
                }

                case 'S':
                {
                    if (!r.TryNumber(out float x2) || !r.TryNumber(out float y2) ||
                        !r.TryNumber(out float x) || !r.TryNumber(out float y)) return path;
                    if (rel) { x2 += cx; y2 += cy; x += cx; y += cy; }
                    bool smooth = prev is 'C' or 'S';
                    float x1 = smooth ? 2f * cx - lcx : cx;
                    float y1 = smooth ? 2f * cy - lcy : cy;
                    path.AddBezier(cx, cy, x1, y1, x2, y2, x, y);
                    lcx = x2; lcy = y2;
                    cx = x; cy = y;
                    prev = 'S';
                    break;
                }

                case 'Q':
                {
                    if (!r.TryNumber(out float qx) || !r.TryNumber(out float qy) ||
                        !r.TryNumber(out float x) || !r.TryNumber(out float y)) return path;
                    if (rel) { qx += cx; qy += cy; x += cx; y += cy; }
                    AddQuad(path, cx, cy, qx, qy, x, y);
                    lqx = qx; lqy = qy;
                    cx = x; cy = y;
                    prev = 'Q';
                    break;
                }

                case 'T':
                {
                    if (!r.TryNumber(out float x) || !r.TryNumber(out float y)) return path;
                    if (rel) { x += cx; y += cy; }
                    bool smooth = prev is 'Q' or 'T';
                    float qx = smooth ? 2f * cx - lqx : cx;
                    float qy = smooth ? 2f * cy - lqy : cy;
                    AddQuad(path, cx, cy, qx, qy, x, y);
                    lqx = qx; lqy = qy;
                    cx = x; cy = y;
                    prev = 'T';
                    break;
                }

                case 'A':
                {
                    if (!r.TryNumber(out float rx) || !r.TryNumber(out float ry) ||
                        !r.TryNumber(out float rot) || !r.TryFlag(out bool largeArc) ||
                        !r.TryFlag(out bool sweep) || !r.TryNumber(out float x) ||
                        !r.TryNumber(out float y)) return path;
                    if (rel) { x += cx; y += cy; }
                    AddArc(path, cx, cy, rx, ry, rot, largeArc, sweep, x, y);
                    cx = x; cy = y;
                    prev = 'A';
                    break;
                }

                case 'Z':
                {
                    path.CloseFigure();
                    cx = sx; cy = sy;
                    prev = 'Z';
                    cmd = null; // после Z пары координат не повторяются
                    break;
                }

                default:
                    return path;
            }
        }

        return path;
    }

    private static void AddLine(GraphicsPath path, List<PointF>? dots,
        ref float cx, ref float cy, float x, float y)
    {
        if (MathF.Abs(x - cx) < 0.05f && MathF.Abs(y - cy) < 0.05f)
            dots?.Add(new PointF(x, y));
        else
            path.AddLine(cx, cy, x, y);

        cx = x;
        cy = y;
    }

    private static void AddQuad(GraphicsPath path,
        float x0, float y0, float qx, float qy, float x, float y)
    {
        const float k = 2f / 3f;
        path.AddBezier(
            x0, y0,
            x0 + k * (qx - x0), y0 + k * (qy - y0),
            x + k * (qx - x), y + k * (qy - y),
            x, y);
    }

    /// <summary>Переводит SVG-дугу в кубические кривые Безье (по 90° на сегмент).</summary>
    private static void AddArc(GraphicsPath path,
        float x1, float y1, float rx, float ry, float rotDeg,
        bool largeArc, bool sweep, float x2, float y2)
    {
        if (rx == 0f || ry == 0f)
        {
            path.AddLine(x1, y1, x2, y2);
            return;
        }

        rx = MathF.Abs(rx);
        ry = MathF.Abs(ry);

        float phi = rotDeg * MathF.PI / 180f;
        float cosPhi = MathF.Cos(phi);
        float sinPhi = MathF.Sin(phi);

        float dx2 = (x1 - x2) / 2f;
        float dy2 = (y1 - y2) / 2f;
        float x1p = cosPhi * dx2 + sinPhi * dy2;
        float y1p = -sinPhi * dx2 + cosPhi * dy2;

        // Радиусы слишком малы — увеличиваем до минимально возможных.
        float lambda = (x1p * x1p) / (rx * rx) + (y1p * y1p) / (ry * ry);
        if (lambda > 1f)
        {
            float s = MathF.Sqrt(lambda);
            rx *= s;
            ry *= s;
        }

        float rx2 = rx * rx;
        float ry2 = ry * ry;
        float num = rx2 * ry2 - rx2 * y1p * y1p - ry2 * x1p * x1p;
        float den = rx2 * y1p * y1p + ry2 * x1p * x1p;
        float coef = den <= 0f ? 0f : MathF.Sqrt(MathF.Max(0f, num / den));
        if (largeArc == sweep) coef = -coef;

        float cxp = coef * (rx * y1p / ry);
        float cyp = coef * (-ry * x1p / rx);

        float cx = cosPhi * cxp - sinPhi * cyp + (x1 + x2) / 2f;
        float cy = sinPhi * cxp + cosPhi * cyp + (y1 + y2) / 2f;

        float ux = (x1p - cxp) / rx;
        float uy = (y1p - cyp) / ry;
        float vx = (-x1p - cxp) / rx;
        float vy = (-y1p - cyp) / ry;

        float theta1 = MathF.Atan2(uy, ux);
        float dTheta = MathF.Atan2(ux * vy - uy * vx, ux * vx + uy * vy);

        if (!sweep && dTheta > 0f) dTheta -= 2f * MathF.PI;
        else if (sweep && dTheta < 0f) dTheta += 2f * MathF.PI;

        int segments = Math.Max(1, (int)MathF.Ceiling(MathF.Abs(dTheta) / (MathF.PI / 2f)));
        float delta = dTheta / segments;
        float t = 4f / 3f * MathF.Tan(delta / 4f);

        float cosT1 = MathF.Cos(theta1);
        float sinT1 = MathF.Sin(theta1);
        float px = cx + rx * cosT1 * cosPhi - ry * sinT1 * sinPhi;
        float py = cy + rx * cosT1 * sinPhi + ry * sinT1 * cosPhi;

        for (int i = 0; i < segments; i++)
        {
            float theta2 = theta1 + delta;
            float cosT2 = MathF.Cos(theta2);
            float sinT2 = MathF.Sin(theta2);

            float qx = cx + rx * cosT2 * cosPhi - ry * sinT2 * sinPhi;
            float qy = cy + rx * cosT2 * sinPhi + ry * sinT2 * cosPhi;

            float d1x = -rx * sinT1 * cosPhi - ry * cosT1 * sinPhi;
            float d1y = -rx * sinT1 * sinPhi + ry * cosT1 * cosPhi;
            float d2x = -rx * sinT2 * cosPhi - ry * cosT2 * sinPhi;
            float d2y = -rx * sinT2 * sinPhi + ry * cosT2 * cosPhi;

            path.AddBezier(
                px, py,
                px + t * d1x, py + t * d1y,
                qx - t * d2x, qy - t * d2y,
                qx, qy);

            px = qx;
            py = qy;
            theta1 = theta2;
            cosT1 = cosT2;
            sinT1 = sinT2;
        }
    }

    /// <summary>Курсор по строке SVG-пути.</summary>
    private sealed class Reader
    {
        private readonly string _s;
        private int _i;

        public Reader(string s) => _s = s;

        private void Skip()
        {
            while (_i < _s.Length && (char.IsWhiteSpace(_s[_i]) || _s[_i] == ',')) _i++;
        }

        public char? PeekCommand()
        {
            Skip();
            if (_i >= _s.Length) return null;
            char c = _s[_i];
            return IsCommand(c) ? c : null;
        }

        public char ReadCommand()
        {
            Skip();
            return _s[_i++];
        }

        private static bool IsCommand(char c) => "MmLlHhVvCcSsQqTtAaZz".IndexOf(c) >= 0;

        public bool TryNumber(out float value)
        {
            value = 0f;
            Skip();
            if (_i >= _s.Length) return false;

            int start = _i;
            if (_s[_i] == '+' || _s[_i] == '-') _i++;

            bool digits = false;
            while (_i < _s.Length && char.IsDigit(_s[_i])) { _i++; digits = true; }

            if (_i < _s.Length && _s[_i] == '.')
            {
                _i++;
                while (_i < _s.Length && char.IsDigit(_s[_i])) { _i++; digits = true; }
            }

            if (!digits)
            {
                _i = start;
                return false;
            }

            if (_i < _s.Length && (_s[_i] == 'e' || _s[_i] == 'E'))
            {
                int save = _i;
                _i++;
                if (_i < _s.Length && (_s[_i] == '+' || _s[_i] == '-')) _i++;
                bool expDigits = false;
                while (_i < _s.Length && char.IsDigit(_s[_i])) { _i++; expDigits = true; }
                if (!expDigits) _i = save;
            }

            value = float.Parse(
                _s.AsSpan(start, _i - start),
                NumberStyles.Float,
                CultureInfo.InvariantCulture);
            return true;
        }

        public bool TryFlag(out bool value)
        {
            value = false;
            Skip();
            if (_i >= _s.Length) return false;

            char c = _s[_i];
            if (c != '0' && c != '1') return false;

            value = c == '1';
            _i++;
            return true;
        }
    }
}
