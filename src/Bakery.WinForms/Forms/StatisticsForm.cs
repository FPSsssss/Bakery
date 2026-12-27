using Bakery.BusinessLogic;

namespace Bakery.WinForms;

/// <summary>Окно отчёта: статистика витрины с карточками показателей и рейтингом цен.</summary>
public sealed class StatisticsForm : Form
{
    public StatisticsForm(Logic logic)
    {
        DoubleBuffered = true;
        BackColor = WarmTheme.Bg;
        ForeColor = WarmTheme.Text;
        Font = WarmTheme.Body;
        Text = "Статистика витрины";
        ClientSize = new Size(780, 680);
        MinimumSize = new Size(680, 560);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;

        var now = DateTime.UtcNow;
        var closeButton = WarmUi.SecondaryButton("Закрыть", 122);
        closeButton.DialogResult = DialogResult.Cancel;
        closeButton.Margin = new Padding(0);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Bg,
            Padding = new Padding(20, 12, 20, 10)
        };
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = WarmTheme.Bg,
            Margin = new Padding(0)
        };
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 98));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        table.Controls.Add(BuildTopRow(logic), 0, 0);
        table.Controls.Add(BuildSecondRow(logic, now), 0, 1);
        table.Controls.Add(BuildMostExpensive(logic), 0, 2);
        table.Controls.Add(BuildRanking(logic), 0, 3);
        body.Controls.Add(table);
        Controls.Add(body);
        WarmUi.AddFooter(this, closeButton);
        CancelButton = closeButton;
        WarmUi.AddDialogHeader(this, "₽", "Статистика витрины",
            "Сводные показатели ассортимента и рейтинг цен");
    }

    private static TableLayoutPanel BuildTopRow(Logic logic)
    {
        var row = NewRow(3);
        row.Margin = new Padding(0, 0, 0, 10);
        AddCard(row, new StatCard("▦", "Позиций на витрине", WarmTheme.Primary, logic.Count.ToString()), 0, 0, true);
        AddCard(row, new StatCard("₽", "Средняя цена", WarmTheme.AccentDark, logic.AveragePrice().ToString("C")), 0, 1, true);
        AddCard(row, new StatCard("Σ", "Стоимость витрины", WarmTheme.Fresh, logic.TotalCost().ToString("C")), 0, 2, false);
        return row;
    }

    private static TableLayoutPanel BuildSecondRow(Logic logic, DateTime now)
    {
        var row = NewRow(2);
        row.Margin = new Padding(0, 0, 0, 10);
        AddCard(row, new StatCard("✓", "Свежих", WarmTheme.Fresh, logic.CountFresh(now).ToString()), 0, 0, true);
        AddCard(row, new StatCard("!", "Просрочено", WarmTheme.Danger, logic.CountExpired(now).ToString()), 0, 1, false);
        return row;
    }

    private static TableLayoutPanel NewRow(int columns)
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = columns,
            RowCount = 1,
            BackColor = WarmTheme.Bg,
            Margin = new Padding(0)
        };
        for (var i = 0; i < columns; i++)
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
        row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        return row;
    }

    private static void AddCard(TableLayoutPanel row, Control card, int rowIndex, int column, bool gapRight)
    {
        card.Margin = new Padding(0, 0, gapRight ? 12 : 0, 0);
        row.Controls.Add(card, column, rowIndex);
    }

    private static RoundedPanel BuildMostExpensive(Logic logic)
    {
        var most = logic.MostExpensive();
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(250, 236, 208),
            BorderColor = Color.FromArgb(230, 200, 143),
            CornerRadius = 16,
            AccentWidth = 6,
            AccentColor = WarmTheme.Accent,
            Padding = new Padding(18, 8, 16, 8),
            Margin = new Padding(0, 0, 0, 10)
        };
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            BackColor = Color.FromArgb(250, 236, 208),
            Margin = new Padding(0)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 48));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        grid.Controls.Add(new PillLabel
        {
            AutoSize = false,
            Size = new Size(34, 34),
            Radius = 17,
            BackColor = WarmTheme.Accent,
            ForeColor = WarmTheme.PrimaryDark,
            Font = WarmTheme.Symbol,
            Text = "★",
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 2, 12, 0)
        }, 0, 0);

        var texts = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.FromArgb(250, 236, 208),
            Margin = new Padding(0)
        };
        texts.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        texts.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        texts.Controls.Add(new Label
        {
            Text = "Самый дорогой хлеб на витрине",
            Font = WarmTheme.SmallBold,
            ForeColor = WarmTheme.Muted,
            BackColor = Color.FromArgb(250, 236, 208),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 0);
        texts.Controls.Add(new Label
        {
            Text = most is null ? "Витрина пуста" : $"«{most.Name}»",
            Font = WarmTheme.BodyBold,
            ForeColor = WarmTheme.PrimaryDark,
            BackColor = Color.FromArgb(250, 236, 208),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            AutoSize = false,
            AutoEllipsis = true,
            UseMnemonic = false
        }, 0, 1);
        grid.Controls.Add(texts, 1, 0);
        grid.Controls.Add(new Label
        {
            Text = most is null ? string.Empty : most.PriceRub.ToString("C"),
            Font = WarmTheme.ValueSmall,
            ForeColor = WarmTheme.PrimaryDark,
            BackColor = Color.FromArgb(250, 236, 208),
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0),
            UseMnemonic = false
        }, 2, 0);

        card.Controls.Add(grid);
        return card;
    }

    private static RoundedPanel BuildRanking(Logic logic)
    {
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Surface,
            BorderColor = WarmTheme.Border,
            CornerRadius = 16,
            Padding = new Padding(16, 8, 16, 12)
        };
        var caption = new Label
        {
            Dock = DockStyle.Top,
            Height = 36,
            Text = "По убыванию цены",
            Font = WarmTheme.SectionTitle,
            ForeColor = WarmTheme.PrimaryDark,
            BackColor = WarmTheme.Surface,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false,
            UseMnemonic = false
        };

        var list = logic.SortedByPriceDescending();
        var maxPrice = list.Count == 0 ? 0m : list.Max(b => b.PriceRub);
        var scroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = WarmTheme.Surface
        };
        var rows = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 3,
            RowCount = Math.Max(1, list.Count),
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0),
            Height = Math.Max(1, list.Count) * 32
        };
        rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        rows.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 96));

        if (list.Count == 0)
        {
            rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            rows.Controls.Add(new Label
            {
                Text = "Нет данных для рейтинга.",
                Font = WarmTheme.Body,
                ForeColor = WarmTheme.Muted,
                BackColor = WarmTheme.Surface,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoSize = false
            }, 0, 0);
            rows.SetColumnSpan(rows.GetControlFromPosition(0, 0)!, 3);
        }
        else
        {
            for (var i = 0; i < list.Count; i++)
            {
                rows.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
                var bread = list[i];
                rows.Controls.Add(new Label
                {
                    Text = bread.Name,
                    Font = WarmTheme.Body,
                    ForeColor = WarmTheme.Text,
                    BackColor = WarmTheme.Surface,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    AutoSize = false,
                    AutoEllipsis = true,
                    UseMnemonic = false
                }, 0, i);
                rows.Controls.Add(new MiniBar
                {
                    Ratio = maxPrice > 0 ? (double)(bread.PriceRub / maxPrice) : 0,
                    BarColor = i == 0 ? WarmTheme.AccentDark : WarmTheme.Accent,
                    TrackColor = Color.FromArgb(238, 226, 204),
                    Anchor = AnchorStyles.Left | AnchorStyles.Right,
                    Width = 120,
                    Margin = new Padding(8, 0, 12, 0)
                }, 1, i);
                rows.Controls.Add(new Label
                {
                    Text = bread.PriceRub.ToString("C"),
                    Font = WarmTheme.BodyBold,
                    ForeColor = WarmTheme.PrimaryDark,
                    BackColor = WarmTheme.Surface,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight,
                    AutoSize = false,
                    UseMnemonic = false
                }, 2, i);
            }
        }

        scroll.Controls.Add(rows);
        card.Controls.Add(scroll);
        card.Controls.Add(caption);
        return card;
    }
}
