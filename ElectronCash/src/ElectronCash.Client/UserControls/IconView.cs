using System.Drawing;
using System.Drawing.Drawing2D;
using ElectronCash.Client.Theming;

namespace ElectronCash.Client.UserControls;

/// <summary>
/// Контрол, который рисует векторную иконку вместо шрифтового глифа.
/// Замена Label с Font = "Segoe MDL2 Assets" (под Wine таких глифов нет).
/// </summary>
public class IconView : Control
{
    private string _icon = string.Empty;
    private Color _iconColor = Theme.TextPrimary;
    private float _strokeWidth = 1.8f;

    public IconView()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        Size = new Size(32, 32);
    }

    /// <summary>Имя иконки Lucide, например "search".</summary>
    public string Icon
    {
        get => _icon;
        set { _icon = value ?? string.Empty; Invalidate(); }
    }

    public Color IconColor
    {
        get => _iconColor;
        set { _iconColor = value; Invalidate(); }
    }

    public float StrokeWidth
    {
        get => _strokeWidth;
        set { _strokeWidth = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = ClientRectangle;
        rect.Inflate(-2, -2);
        IconPainter.Draw(e.Graphics, _icon, rect, _iconColor, _strokeWidth);
    }
}
