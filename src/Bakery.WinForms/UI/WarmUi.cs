using System.ComponentModel;
using System.Drawing.Drawing2D;
using Bakery.Model.Models;

namespace Bakery.WinForms;

/// <summary>Вспомогательные методы тёплого оформления: кнопки, заголовки, таблица, карточки.</summary>
internal static class WarmUi
{
    public static Label MakeLabel(string text, Font font, Color color) => new()
    {
        Text = text,
        Font = font,
        ForeColor = color,
        BackColor = Color.Transparent,
        AutoSize = true,
        Margin = new Padding(0),
        UseMnemonic = false
    };

    public static Color Mix(Color a, Color b, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return Color.FromArgb(
            (int)Math.Round(a.A + (b.A - a.A) * t),
            (int)Math.Round(a.R + (b.R - a.R) * t),
            (int)Math.Round(a.G + (b.G - a.G) * t),
            (int)Math.Round(a.B + (b.B - a.B) * t));
    }

    public static Color Tint(Color color, float whiteAmount) => Mix(color, Color.White, whiteAmount);

    public static RoundedButton PrimaryButton(string text, int width) => new()
    {
        Text = text,
        Width = width,
        Height = 38,
        CornerRadius = 11,
        FillColor = WarmTheme.Accent,
        HoverColor = Color.FromArgb(238, 180, 76),
        PressedColor = WarmTheme.AccentDark,
        ForeColor = WarmTheme.PrimaryDark,
        OutlineColor = Color.FromArgb(196, 136, 34),
        OutlineThickness = 1f,
        Margin = new Padding(0, 0, 8, 0)
    };

    public static RoundedButton SecondaryButton(string text, int width) => new()
    {
        Text = text,
        Width = width,
        Height = 38,
        CornerRadius = 11,
        FillColor = WarmTheme.Surface,
        HoverColor = WarmTheme.SurfaceAlt,
        PressedColor = Color.FromArgb(232, 212, 178),
        ForeColor = WarmTheme.Primary,
        OutlineColor = WarmTheme.Border,
        OutlineThickness = 1f,
        Margin = new Padding(0, 0, 8, 0)
    };

    public static RoundedButton DangerButton(string text, int width) => new()
    {
        Text = text,
        Width = width,
        Height = 38,
        CornerRadius = 11,
        FillColor = WarmTheme.DangerBg,
        HoverColor = Color.FromArgb(247, 214, 206),
        PressedColor = Color.FromArgb(240, 194, 184),
        ForeColor = WarmTheme.Danger,
        OutlineColor = Color.FromArgb(239, 198, 189),
        OutlineThickness = 1f,
        Margin = new Padding(0, 0, 8, 0)
    };

    public static Color SourceColor(WaterSource source) => source switch
    {
        WaterSource.Spring => Color.FromArgb(47, 125, 79),
        WaterSource.Artesian => Color.FromArgb(43, 108, 176),
        WaterSource.Tap => Color.FromArgb(183, 121, 31),
        WaterSource.Filtered => Color.FromArgb(107, 124, 147),
        _ => WarmTheme.Muted
    };

    /// <summary>Добавляет декоративные полупрозрачные окружности на градиентную шапку.</summary>
    public static void AddDecorCircles(Control control)
    {
        control.Paint += (_, e) =>
        {
            if (control.Width < 120 || control.Height < 24)
                return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var soft = new SolidBrush(Color.FromArgb(18, 255, 244, 220));
            using var softer = new SolidBrush(Color.FromArgb(13, 255, 244, 220));
            using var ring = new Pen(Color.FromArgb(34, 255, 240, 205), 2f);
            g.FillEllipse(soft, control.Width - 150, -70, 200, 200);
            g.FillEllipse(softer, control.Width - 70, 18, 130, 130);
            g.DrawEllipse(ring, control.Width - 265, 26, 104, 104);
        };
    }

    /// <summary>Градиентная шапка диалогового окна (добавляется в форму Dock=Top).</summary>
    public static Panel AddDialogHeader(Form form, string glyph, string title, string subtitle)
    {
        var header = new GradientPanel
        {
            Dock = DockStyle.Top,
            Height = 88,
            ColorFrom = WarmTheme.HeaderFrom,
            ColorTo = WarmTheme.HeaderTo,
            Padding = new Padding(20, 13, 20, 11)
        };
        AddDecorCircles(header);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var badge = new PillLabel
        {
            AutoSize = false,
            Size = new Size(42, 42),
            Radius = 21,
            BackColor = WarmTheme.Accent,
            ForeColor = WarmTheme.PrimaryDark,
            Font = WarmTheme.Symbol,
            Text = glyph,
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 14, 0)
        };

        var texts = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        texts.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        texts.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        texts.Controls.Add(new Label
        {
            Text = title,
            Font = WarmTheme.DialogTitle,
            ForeColor = WarmTheme.OnHeader,
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            AutoSize = false,
            UseMnemonic = false,
            Margin = new Padding(0)
        }, 0, 0);
        texts.Controls.Add(new Label
        {
            Text = subtitle,
            Font = WarmTheme.Small,
            ForeColor = WarmTheme.OnHeaderMuted,
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            AutoSize = false,
            UseMnemonic = false,
            Margin = new Padding(0)
        }, 0, 1);

        layout.Controls.Add(badge, 0, 0);
        layout.Controls.Add(texts, 1, 0);
        header.Controls.Add(layout);
        form.Controls.Add(header);
        return header;
    }

    /// <summary>Нижняя панель с кнопками (добавляется в форму Dock=Bottom).</summary>
    public static FlowLayoutPanel AddFooter(Form form, params Control[] buttons)
    {
        var footer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 64,
            BackColor = form.BackColor,
            Padding = new Padding(20, 10, 14, 14)
        };
        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            BackColor = Color.Transparent,
            WrapContents = false,
            Margin = new Padding(0)
        };
        flow.Controls.AddRange(buttons);
        footer.Controls.Add(flow);
        form.Controls.Add(footer);
        return flow;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.BackgroundColor = WarmTheme.Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = WarmTheme.Border;
        grid.RowHeadersVisible = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AllowUserToOrderColumns = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 42;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = WarmTheme.Primary,
            ForeColor = WarmTheme.OnHeader,
            Font = WarmTheme.SmallBold,
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(5, 0, 5, 0),
            SelectionBackColor = WarmTheme.Primary,
            SelectionForeColor = WarmTheme.OnHeader,
            WrapMode = DataGridViewTriState.False
        };
        grid.RowTemplate.Height = 38;
        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = WarmTheme.Surface,
            ForeColor = WarmTheme.Text,
            Font = WarmTheme.Body,
            SelectionBackColor = Color.FromArgb(246, 223, 182),
            SelectionForeColor = WarmTheme.PrimaryDark,
            Padding = new Padding(5, 0, 5, 0),
            NullValue = "—",
            WrapMode = DataGridViewTriState.False
        };
        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(252, 247, 237),
            ForeColor = WarmTheme.Text,
            Font = WarmTheme.Body,
            SelectionBackColor = Color.FromArgb(246, 223, 182),
            SelectionForeColor = WarmTheme.PrimaryDark,
            Padding = new Padding(5, 0, 5, 0),
            WrapMode = DataGridViewTriState.False
        };
    }

    public static DataGridViewTextBoxColumn GridColumn(string header, string property, int weight, bool numeric = false, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            HeaderText = header,
            DataPropertyName = property,
            FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.NotSortable
        };
        var alignment = numeric ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
        column.DefaultCellStyle.Alignment = alignment;
        column.HeaderCell.Style.Alignment = alignment;
        if (!string.IsNullOrEmpty(format))
            column.DefaultCellStyle.Format = format;
        return column;
    }

    /// <summary>Подсвечивает статус и качество хлеба в таблице.</summary>
    public static void AttachStatusFormatting(DataGridView grid)
    {
        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.Value is null)
                return;

            var property = grid.Columns[e.ColumnIndex].DataPropertyName;
            if (property == nameof(Bread.StatusText))
            {
                var expired = string.Equals(e.Value.ToString(), "просрочен", StringComparison.OrdinalIgnoreCase);
                e.CellStyle!.ForeColor = expired ? WarmTheme.Danger : WarmTheme.Fresh;
                e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                e.CellStyle.Font = WarmTheme.BodyBold;
            }
            else if (property == nameof(Bread.QualityText))
            {
                var text = e.Value.ToString();
                if (text is "отличное" or "брак")
                {
                    e.CellStyle!.Font = WarmTheme.BodyBold;
                    e.CellStyle.ForeColor = text == "брак" ? WarmTheme.Danger : WarmTheme.PrimaryDark;
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                }
            }
        };
    }
}

/// <summary>Карточка показателя в тёплом стиле: круглая иконка слева, подпись и значение справа.</summary>
public sealed class StatCard : RoundedPanel
{
    private readonly Label _valueLabel;

    public StatCard(string glyph, string title, Color accent, string initialValue = "0", Font? valueFont = null)
    {
        BackColor = WarmTheme.Surface;
        BorderColor = WarmTheme.Border;
        BorderThickness = 1f;
        CornerRadius = 16;
        Padding = new Padding(14, 10, 12, 10);
        Dock = DockStyle.Fill;
        Margin = new Padding(0);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 58));

        var icon = new PillLabel
        {
            AutoSize = false,
            Size = new Size(38, 38),
            Radius = 19,
            BackColor = WarmUi.Tint(accent, 0.84f),
            ForeColor = accent,
            Font = WarmTheme.Symbol,
            Text = glyph,
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 0, 10, 0)
        };
        grid.Controls.Add(icon, 0, 0);
        grid.SetRowSpan(icon, 2);

        grid.Controls.Add(new Label
        {
            Text = title,
            Font = WarmTheme.SmallBold,
            ForeColor = WarmTheme.Muted,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            AutoSize = false,
            UseMnemonic = false,
            Margin = new Padding(0)
        }, 1, 0);

        _valueLabel = new Label
        {
            Text = initialValue,
            Font = valueFont ?? WarmTheme.Value,
            ForeColor = WarmTheme.Text,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            AutoSize = false,
            UseMnemonic = false,
            Margin = new Padding(0)
        };
        grid.Controls.Add(_valueLabel, 1, 1);
        Controls.Add(grid);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Value
    {
        get => _valueLabel.Text;
        set => _valueLabel.Text = value;
    }
}
