using System.Drawing;
using System.Drawing.Drawing2D;
using ElectronCash.Client.Theming;

namespace ElectronCash.Client.UserControls;

/// <summary>
/// Карточка статистики с заголовком, значением и иконкой.
/// </summary>
public class StatCard : Control
{
    private string _title = string.Empty;
    private string _value = string.Empty;
    private string _icon = string.Empty;
    private Color _accentColor = Theme.Accent;

    public StatCard()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | 
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Size = new Size(180, 100);
        MinimumSize = new Size(150, 80);
        Font = Theme.RegularFont;
    }

    /// <summary>Заголовок карточки.</summary>
    public string Title
    {
        get => _title;
        set { _title = value; Invalidate(); }
    }

    /// <summary>Значение (крупные цифры).</summary>
    public string Value
    {
        get => _value;
        set { _value = value; Invalidate(); }
    }

    /// <summary>Иконка (имя Lucide, например "package").</summary>
    public string Icon
    {
        get => _icon;
        set { _icon = value; Invalidate(); }
    }

    /// <summary>Акцентный цвет для иконки и акцентной полоски.</summary>
    public Color AccentColor
    {
        get => _accentColor;
        set { _accentColor = value; Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var rect = ClientRectangle;
        rect.Width -= 1;
        rect.Height -= 1;

        // Фон
        Theme.FillRoundedRect(g, rect, 12, Theme.Surface);
        Theme.DrawRoundedBorder(g, rect, 12, Theme.Border, 1f);

        // Акцентная полоска сверху
        var barRect = new Rectangle(rect.X + 1, rect.Y + 1, rect.Width - 2, 4);
        Theme.FillRoundedRect(g, barRect, 2, _accentColor);

        // Иконка
        if (!string.IsNullOrEmpty(_icon))
        {
            var iconRect = new Rectangle(rect.X + 16, rect.Y + 16, 40, 40);
            IconPainter.Draw(g, _icon, iconRect, _accentColor, 1.9f);
        }

        // Значение (крупно)
        if (!string.IsNullOrEmpty(_value))
        {
            using (var brush = new SolidBrush(Theme.TextPrimary))
            {
                var valueRect = new Rectangle(rect.X + 16, rect.Y + 50, rect.Width - 32, 36);
                var sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near };
                g.DrawString(_value, Theme.LargeNumberFont, brush, valueRect, sf);
            }
        }

        // Заголовок
        if (!string.IsNullOrEmpty(_title))
        {
            using (var brush = new SolidBrush(Theme.TextSecondary))
            {
                var titleRect = new Rectangle(rect.X + 16, rect.Y + 78, rect.Width - 32, 20);
                var sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near, Trimming = StringTrimming.EllipsisCharacter };
                g.DrawString(_title, Theme.SmallFont, brush, titleRect, sf);
            }
        }
    }

    public void ApplyTheme()
    {
        Invalidate();
    }
}