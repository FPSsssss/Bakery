using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bakery.WinForms;

/// <summary>Панель со скруглёнными углами (отсечение Region) и опциональной рамкой/акцентной полосой.</summary>
public class RoundedPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 16;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.Empty;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float BorderThickness { get; set; } = 1f;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color AccentColor { get; set; } = Color.Empty;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int AccentWidth { get; set; }

    public RoundedPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateRegion();
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        UpdateRegion();
    }

    private void UpdateRegion()
    {
        if (Width <= 0 || Height <= 0)
            return;
        using var path = WarmTheme.RoundRect(new RectangleF(0, 0, Width, Height), CornerRadius);
        Region = new Region(path);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (AccentWidth > 0 && !AccentColor.IsEmpty)
        {
            using var accent = new SolidBrush(AccentColor);
            g.FillRectangle(accent, 0, 0, AccentWidth, Height);
        }

        if (BorderThickness > 0 && !BorderColor.IsEmpty)
        {
            using var path = WarmTheme.RoundRect(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), CornerRadius);
            using var pen = new Pen(BorderColor, BorderThickness);
            g.DrawPath(pen, path);
        }
    }
}

/// <summary>Панель с линейным градиентом (фон рисуется в OnPaintBackground, чтобы работали прозрачные дочерние подписи).</summary>
public class GradientPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorFrom { get; set; } = Color.Empty;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorTo { get; set; } = Color.Empty;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float Angle { get; set; }

    public GradientPanel()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (Width <= 0 || Height <= 0)
            return;

        if (ColorFrom.IsEmpty || ColorTo.IsEmpty)
        {
            base.OnPaintBackground(e);
            return;
        }

        using var brush = new LinearGradientBrush(new Rectangle(-1, -1, Width + 1, Height + 1), ColorFrom, ColorTo, Angle);
        e.Graphics.FillRectangle(brush, ClientRectangle);
    }
}

/// <summary>Метка-«пилюля» со скруглёнными краями.</summary>
public sealed class PillLabel : Label
{
    private int _radius = 14;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius
    {
        get => _radius;
        set
        {
            _radius = value;
            UpdateShape();
            Invalidate();
        }
    }

    public PillLabel()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        AutoSize = true;
        Padding = new Padding(9, 4, 9, 4);
        TextAlign = ContentAlignment.MiddleCenter;
        UseMnemonic = false;
    }

    public void UpdateShape()
    {
        Invalidate();
    }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        // Фон-«пилюля» рисуется в OnPaint, чтобы скругление сохранялось при любом способе отрисовки.
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        if (BackColor != Color.Transparent && BackColor.A > 0)
        {
            using var path = WarmTheme.RoundRect(new RectangleF(0, 0, Width, Height), Radius);
            using var brush = new SolidBrush(BackColor);
            g.FillPath(brush, path);
        }

        TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height), ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Invalidate();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        Invalidate();
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }
}

/// <summary>Кнопка со скруглёнными углами и собственными состояниями наведения/нажатия.</summary>
public sealed class RoundedButton : Button
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int CornerRadius { get; set; } = 12;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color FillColor { get; set; } = WarmTheme.Accent;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HoverColor { get; set; } = Color.FromArgb(238, 180, 76);
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color PressedColor { get; set; } = WarmTheme.AccentDark;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color OutlineColor { get; set; } = Color.Empty;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public float OutlineThickness { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color DisabledFill { get; set; } = Color.FromArgb(230, 220, 204);
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color DisabledForeColor { get; set; } = Color.FromArgb(160, 145, 125);

    private bool _hover;
    private bool _down;

    public RoundedButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = WarmTheme.Button;
        Cursor = Cursors.Hand;
        Height = 38;
        UseVisualStyleBackColor = false;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        _down = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _down = true;
            Invalidate();
        }

        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _down = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        var g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
        var fill = !Enabled ? DisabledFill : _down ? PressedColor : _hover ? HoverColor : FillColor;

        using (var path = WarmTheme.RoundRect(bounds, CornerRadius))
        using (var brush = new SolidBrush(fill))
            g.FillPath(brush, path);

        if (OutlineThickness > 0 && !OutlineColor.IsEmpty)
        {
            using var path = WarmTheme.RoundRect(bounds, CornerRadius);
            using var pen = new Pen(OutlineColor, OutlineThickness);
            g.DrawPath(pen, path);
        }

        TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height),
            Enabled ? ForeColor : DisabledForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }
}

/// <summary>Обёртка поля ввода: скруглённая подложка с рамкой и подсветкой фокуса.</summary>
public sealed class InputHost : RoundedPanel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Control Input { get; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NormalBorder { get; set; } = WarmTheme.Border;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color FocusBorder { get; set; } = WarmTheme.AccentDark;

    public InputHost(Control input, int height = 36)
    {
        Input = input;
        CornerRadius = 10;
        BackColor = WarmTheme.Surface;
        BorderColor = NormalBorder;
        BorderThickness = 1f;
        Padding = new Padding(10, 4, 8, 4);
        Height = height;
        Width = 280;
        Margin = new Padding(0);

        input.Dock = DockStyle.Fill;
        input.Font = WarmTheme.Body;
        input.ForeColor = WarmTheme.Text;
        input.BackColor = WarmTheme.Surface;
        switch (input)
        {
            case TextBox textBox:
                textBox.BorderStyle = BorderStyle.None;
                break;
            case ComboBox comboBox:
                comboBox.FlatStyle = FlatStyle.Flat;
                break;
            case NumericUpDown numeric:
                numeric.BorderStyle = BorderStyle.None;
                break;
            case DateTimePicker picker:
                picker.CalendarForeColor = WarmTheme.Text;
                picker.CalendarMonthBackground = WarmTheme.Surface;
                picker.CalendarTitleBackColor = WarmTheme.Primary;
                picker.CalendarTitleForeColor = WarmTheme.OnHeader;
                break;
        }

        Controls.Add(input);
        input.Enter += (_, _) =>
        {
            BorderColor = FocusBorder;
            BorderThickness = 1.6f;
            Invalidate();
        };
        input.Leave += (_, _) =>
        {
            BorderColor = NormalBorder;
            BorderThickness = 1f;
            Invalidate();
        };
    }
}

/// <summary>Горизонтальная полоска-индикатор для рейтинга в отчётах.</summary>
public sealed class MiniBar : Control
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public double Ratio { get; set; }
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BarColor { get; set; } = WarmTheme.Accent;
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TrackColor { get; set; } = WarmTheme.SurfaceAlt;

    public MiniBar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Height = 12;
        TabStop = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var ratio = Math.Clamp(Ratio, 0d, 1d);
        var track = new RectangleF(0, 1, Width - 1, Height - 2);
        using (var trackPath = WarmTheme.RoundRect(track, track.Height / 2f))
        using (var trackBrush = new SolidBrush(TrackColor))
            g.FillPath(trackBrush, trackPath);

        if (ratio <= 0)
            return;

        var width = (float)Math.Max(track.Height, (track.Width) * ratio);
        var bar = new RectangleF(track.X, track.Y, Math.Min(width, track.Width), track.Height);
        using var barPath = WarmTheme.RoundRect(bar, bar.Height / 2f);
        using var barBrush = new SolidBrush(BarColor);
        g.FillPath(barBrush, barPath);
    }
}
