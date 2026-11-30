using System.Drawing;
using System.Drawing.Drawing2D;
using ElectronCash.Client.Theming;

namespace ElectronCash.Client.UserControls;

/// <summary>
/// Чип (тег/метка) для отображения категорий, статусов и т.д.
/// </summary>
public class ChipControl : Control
{
    private string _text = string.Empty;
    private string _icon = string.Empty;
    private Color _backgroundColor = Theme.SurfaceElevated;
    private Color _textColor = Theme.TextPrimary;
    private bool _removable;
    private bool _removeHover;
    private bool _selected;

    public ChipControl()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | 
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        Height = 28;
        MinimumSize = new Size(60, 28);
        Font = Theme.SmallFont;
        Cursor = Cursors.Hand;
    }

    /// <summary>Текст чипа.</summary>
    public string ChipText
    {
        get => _text;
        set { _text = value; UpdateSize(); Invalidate(); }
    }

    /// <summary>Иконка (имя Lucide, например "tag").</summary>
    public string Icon
    {
        get => _icon;
        set { _icon = value; UpdateSize(); Invalidate(); }
    }

    /// <summary>Цвет фона.</summary>
    public Color BackgroundColor
    {
        get => _backgroundColor;
        set { _backgroundColor = value; Invalidate(); }
    }

    /// <summary>Цвет текста.</summary>
    public Color TextColor
    {
        get => _textColor;
        set { _textColor = value; Invalidate(); }
    }

    /// <summary>Показывать кнопку удаления.</summary>
    public bool Removable
    {
        get => _removable;
        set { _removable = value; UpdateSize(); Invalidate(); }
    }

    /// <summary>Состояние выбора (для фильтров).</summary>
    public bool Selected
    {
        get => _selected;
        set { _selected = value; Invalidate(); }
    }

    /// <summary>Событие удаления чипа.</summary>
    public event EventHandler? RemoveClicked;

    private void UpdateSize()
    {
        using (var g = CreateGraphics())
        {
            if (g == null) return;
            
                int textWidth = string.IsNullOrEmpty(_text) ? 0 : (int)Math.Ceiling(g.MeasureString(_text, Font).Width);
            int iconWidth = string.IsNullOrEmpty(_icon) ? 0 : 20;
            int removeWidth = _removable ? 24 : 0;
                int padding = 24; // 12 left + 12 right
                int gap = (string.IsNullOrEmpty(_icon) || string.IsNullOrEmpty(_text)) ? 0 : 6;
            
            Width = padding + iconWidth + gap + textWidth + removeWidth;
            
            // Minimum width to prevent text clipping
                if (Width < 72) Width = 72;
        }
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
        Color bgColor = _selected ? Theme.Accent : _backgroundColor;
        Color txtColor = _selected ? Theme.Background : _textColor;

        Theme.FillRoundedRect(g, rect, 14, bgColor);

        // Тонкая рамка для невыбранных
        if (!_selected)
            Theme.DrawRoundedBorder(g, rect, 14, Theme.Border, 1f);

        int x = 12;
        int centerY = rect.Y + rect.Height / 2;

        // Иконка
        if (!string.IsNullOrEmpty(_icon))
        {
            var iconRect = new Rectangle(x, centerY - 10, 20, 20);
            IconPainter.Draw(g, _icon, iconRect, txtColor, 1.6f);
            x += 20 + 6;
        }

        // Текст
        if (!string.IsNullOrEmpty(_text))
        {
            using (var brush = new SolidBrush(txtColor))
            {
                var textRect = new Rectangle(x, rect.Y, Width - x - (_removable ? 24 : 12), rect.Height);
                var sf = new StringFormat 
                { 
                    Alignment = StringAlignment.Near, 
                    LineAlignment = StringAlignment.Center, 
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                };
                g.DrawString(_text, Font, brush, textRect, sf);
            }
        }

        // Кнопка удаления
        if (_removable)
        {
            var removeRect = new Rectangle(Width - 28, centerY - 10, 20, 20);
            Color removeBg = _removeHover ? Theme.Danger : Color.Transparent;
            Color removeIconColor = _removeHover ? Color.White : txtColor;

            if (removeBg != Color.Transparent)
            {
                Theme.FillRoundedRect(g, removeRect, 10, removeBg);
            }

            var closeRect = new Rectangle(removeRect.X + 4, removeRect.Y + 4, removeRect.Width - 8, removeRect.Height - 8);
            IconPainter.Draw(g, "x", closeRect, removeIconColor, 1.6f);
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        if (_removable)
        {
            var removeRect = new Rectangle(Width - 28, Height / 2 - 10, 20, 20);
            if (removeRect.Contains(PointToClient(Cursor.Position)))
            {
                _removeHover = true;
                Invalidate();
            }
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _removeHover = false;
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        
        if (_removable)
        {
            var removeRect = new Rectangle(Width - 28, Height / 2 - 10, 20, 20);
            if (removeRect.Contains(e.Location))
            {
                RemoveClicked?.Invoke(this, EventArgs.Empty);
                return;
            }
        }
    }

    public void ApplyTheme()
    {
        Invalidate();
    }
}