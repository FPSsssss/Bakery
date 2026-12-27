using Bakery.BusinessLogic;
using Bakery.Model.Models;

namespace Bakery.WinForms;

/// <summary>Окно отчёта: просроченный хлеб (бизнес-функция 2).</summary>
public sealed class ExpiredForm : Form
{
    public ExpiredForm(Logic logic)
    {
        DoubleBuffered = true;
        BackColor = WarmTheme.Bg;
        ForeColor = WarmTheme.Text;
        Font = WarmTheme.Body;
        Text = "Просроченный хлеб";
        ClientSize = new Size(720, 540);
        MinimumSize = new Size(580, 420);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;

        var now = DateTime.UtcNow;
        var expired = logic.GetExpiredBreads(now);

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

        if (expired.Count == 0)
            flow.Controls.Add(CreateEmptyState(logic.CountFresh(now)));
        else
            foreach (var bread in expired)
                flow.Controls.Add(CreateExpiredCard(bread, now));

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
        WarmUi.AddDialogHeader(this, "!", "Просроченный хлеб",
            $"Бизнес-функция 2 · просрочено {expired.Count} из {logic.Count} позиций");
    }

    private static RoundedPanel CreateEmptyState(int freshCount)
    {
        var card = new RoundedPanel
        {
            BackColor = WarmTheme.Surface,
            BorderColor = WarmUi.Mix(WarmTheme.Fresh, WarmTheme.Border, 0.55f),
            CornerRadius = 18,
            Height = 210,
            Width = 640,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(24)
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.Controls.Add(new PillLabel
        {
            AutoSize = false,
            Size = new Size(58, 58),
            Radius = 29,
            BackColor = WarmTheme.FreshBg,
            ForeColor = WarmTheme.Fresh,
            Font = new Font("Segoe UI Symbol", 18f, FontStyle.Bold),
            Text = "✓",
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.None,
            Margin = new Padding(0)
        }, 0, 0);
        layout.Controls.Add(new Label
        {
            Text = "Просроченного хлеба нет",
            Font = WarmTheme.SectionTitle,
            ForeColor = WarmTheme.PrimaryDark,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 1);
        layout.Controls.Add(new Label
        {
            Text = $"Все {freshCount} поз. на витрине свежие — срок годности соблюдён.",
            Font = WarmTheme.Body,
            ForeColor = WarmTheme.Muted,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopCenter,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 2);
        card.Controls.Add(layout);
        return card;
    }

    private static RoundedPanel CreateExpiredCard(Bread bread, DateTime now)
    {
        var days = Math.Max(0, (now - bread.ExpirationDate).TotalDays);
        var card = new RoundedPanel
        {
            BackColor = WarmTheme.Surface,
            BorderColor = WarmTheme.Border,
            CornerRadius = 16,
            AccentWidth = 6,
            AccentColor = WarmTheme.Danger,
            Height = 94,
            Width = 640,
            Margin = new Padding(0, 0, 0, 12),
            Padding = new Padding(22, 12, 16, 10)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(new Label
        {
            Text = bread.Name,
            Font = WarmTheme.BodyBold,
            ForeColor = WarmTheme.PrimaryDark,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false,
            AutoEllipsis = true,
            UseMnemonic = false
        }, 0, 0);
        layout.Controls.Add(new PillLabel
        {
            Text = $"просрочен на {days:F1} сут.",
            BackColor = WarmTheme.DangerBg,
            ForeColor = WarmTheme.Danger,
            Font = WarmTheme.SmallBold,
            Radius = 13,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(8, 2, 0, 0)
        }, 1, 0);
        layout.Controls.Add(new Label
        {
            Text = $"Срок истёк {bread.ExpirationDate:g}   ·   выпечен {bread.BakedAt:g}   ·   вода: {bread.WaterName}",
            Font = WarmTheme.Small,
            ForeColor = WarmTheme.Muted,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            AutoSize = false,
            AutoEllipsis = true,
            UseMnemonic = false,
            Margin = new Padding(0, 2, 0, 0)
        }, 0, 1);
        layout.SetColumnSpan(layout.GetControlFromPosition(0, 1)!, 2);

        card.Controls.Add(layout);
        return card;
    }
}
