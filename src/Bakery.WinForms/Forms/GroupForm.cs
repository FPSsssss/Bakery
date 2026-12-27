using Bakery.BusinessLogic;
using Bakery.Model.Models;

namespace Bakery.WinForms;

/// <summary>Окно отчёта: группировка хлеба по источнику воды (бизнес-функция 1).</summary>
public sealed class GroupForm : Form
{
    public GroupForm(Logic logic)
    {
        DoubleBuffered = true;
        BackColor = WarmTheme.Bg;
        ForeColor = WarmTheme.Text;
        Font = WarmTheme.Body;
        Text = "Группировка хлеба по источнику воды";
        ClientSize = new Size(720, 590);
        MinimumSize = new Size(560, 420);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;

        var closeButton = WarmUi.SecondaryButton("Закрыть", 122);
        closeButton.DialogResult = DialogResult.Cancel;
        closeButton.Margin = new Padding(0);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Bg,
            Padding = new Padding(20, 12, 20, 8)
        };
        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Bg,
            Padding = new Padding(0, 0, 4, 0),
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true
        };

        var groups = logic.GroupBreadsByWaterSource()
            .Where(g => g.Value.Count > 0)
            .ToList();
        if (groups.Count == 0)
        {
            flow.Controls.Add(new RoundedPanel
            {
                BackColor = WarmTheme.Surface,
                BorderColor = WarmTheme.Border,
                CornerRadius = 16,
                Height = 150,
                Width = 620,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(24),
                Controls =
                {
                    new Label
                    {
                        Dock = DockStyle.Fill,
                        Text = "На витрине пока нет хлеба — группировать нечего.",
                        Font = WarmTheme.Body,
                        ForeColor = WarmTheme.Muted,
                        BackColor = WarmTheme.Surface,
                        TextAlign = ContentAlignment.MiddleCenter,
                        UseMnemonic = false
                    }
                }
            });
        }

        foreach (var (source, breads) in groups)
            flow.Controls.Add(CreateGroupCard(source, breads));

        void ResizeCards()
        {
            var scroll = flow.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
            var width = Math.Max(320, flow.ClientSize.Width - flow.Padding.Horizontal - scroll - 2);
            foreach (Control control in flow.Controls)
                control.Width = width;
        }

        flow.Resize += (_, _) => ResizeCards();
        flow.ControlAdded += (_, _) => ResizeCards();
        Shown += (_, _) => ResizeCards();

        body.Controls.Add(flow);
        Controls.Add(body);
        WarmUi.AddFooter(this, closeButton);
        CancelButton = closeButton;
        WarmUi.AddDialogHeader(this, "≡", "Группировка по источнику воды",
            "Бизнес-функция 1 · сколько хлеба испечено на каждой воде");
    }

    private static RoundedPanel CreateGroupCard(WaterSource source, List<Bread> breads)
    {
        var accent = WarmUi.SourceColor(source);
        var card = new RoundedPanel
        {
            BackColor = WarmTheme.Surface,
            BorderColor = WarmTheme.Border,
            CornerRadius = 16,
            AccentWidth = 6,
            AccentColor = accent,
            Height = 72 + breads.Count * 32,
            Width = 640,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(22, 12, 16, 10)
        };

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 40,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        header.Controls.Add(new Label
        {
            Text = Capitalize(source.ToDisplayString()),
            Font = WarmTheme.SectionTitle,
            ForeColor = WarmTheme.PrimaryDark,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 0);
        header.Controls.Add(new Label
        {
            Text = $"на сумму {breads.Sum(b => b.PriceRub):C}",
            Font = WarmTheme.Small,
            ForeColor = WarmTheme.Muted,
            BackColor = WarmTheme.Surface,
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0, 0, 12, 0),
            UseMnemonic = false
        }, 1, 0);
        var badge = new PillLabel
        {
            Text = $"{breads.Count} шт.",
            BackColor = WarmUi.Tint(accent, 0.82f),
            ForeColor = accent,
            Font = WarmTheme.SmallBold,
            Radius = 13,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0)
        };
        header.Controls.Add(badge, 2, 0);

        var items = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = Math.Max(1, breads.Count),
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        items.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var i = 0; i < breads.Count; i++)
        {
            items.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            var bread = breads[i];
            items.Controls.Add(new Label
            {
                Text = $"•   {bread.Name} — {bread.WeightGrams:F0} г, {bread.PriceRub:C}   ·   качество: {bread.QualityText}",
                Font = WarmTheme.Body,
                ForeColor = WarmTheme.Text,
                BackColor = WarmTheme.Surface,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false,
                AutoEllipsis = true,
                UseMnemonic = false,
                Margin = new Padding(0)
            }, 0, i);
        }

        card.Controls.Add(items);
        card.Controls.Add(header);
        return card;
    }

    private static string Capitalize(string text) =>
        string.IsNullOrEmpty(text) ? text : char.ToUpperInvariant(text[0]) + text[1..];
}
