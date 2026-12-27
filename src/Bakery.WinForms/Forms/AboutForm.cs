namespace Bakery.WinForms;

/// <summary>Окно «О программе» в тёплом фирменном стиле.</summary>
public sealed class AboutForm : Form
{
    public AboutForm()
    {
        DoubleBuffered = true;
        BackColor = WarmTheme.Bg;
        ForeColor = WarmTheme.Text;
        Font = WarmTheme.Body;
        Text = "О программе";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(650, 492);

        var okButton = WarmUi.PrimaryButton("Закрыть", 126);
        okButton.DialogResult = DialogResult.OK;
        okButton.Margin = new Padding(0);

        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Bg,
            Padding = new Padding(20, 12, 20, 10)
        };
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Surface,
            BorderColor = WarmTheme.Border,
            CornerRadius = 18,
            Padding = new Padding(22, 16, 22, 16)
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(BuildBrand(), 0, 0);
        layout.Controls.Add(new Label
        {
            Text = "ТРЁХСЛОЙНАЯ АРХИТЕКТУРА",
            Font = WarmTheme.SmallBold,
            ForeColor = WarmTheme.Muted,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 1);
        layout.Controls.Add(BuildLayers(), 0, 2);
        layout.Controls.Add(new Label
        {
            Text = "Сущность «Хлеб» содержит свойство другой сущности — «Вода» (Bread.Water).\n" +
                   "Все операции выполняются через класс Logic; слой модели изолирован от представлений.\n\n" +
                   "Хранение: bakery.json — JSON-файл рядом с приложением.\n" +
                   "Запуск: Bakery.WinForms (это окно) или консольное приложение Bakery.ConsoleApp.",
            Font = WarmTheme.Body,
            ForeColor = WarmTheme.Text,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            AutoSize = false,
            UseMnemonic = false,
            Margin = new Padding(0, 10, 0, 0)
        }, 0, 3);

        card.Controls.Add(layout);
        body.Controls.Add(card);
        Controls.Add(body);
        WarmUi.AddFooter(this, okButton);
        AcceptButton = okButton;
        CancelButton = okButton;
        WarmUi.AddDialogHeader(this, "i", "О программе",
            "Пекарня «Золотая корочка» · практическая работа №1");
    }

    private static TableLayoutPanel BuildBrand()
    {
        var brand = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 66));
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        brand.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        brand.Controls.Add(new PillLabel
        {
            AutoSize = false,
            Size = new Size(50, 50),
            Radius = 25,
            BackColor = WarmTheme.Accent,
            ForeColor = WarmTheme.PrimaryDark,
            Font = WarmTheme.Monogram,
            Text = "ЗК",
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 2, 14, 0)
        }, 0, 0);

        var texts = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        texts.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        texts.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        texts.Controls.Add(new Label
        {
            Text = "Пекарня «Золотая корочка»",
            Font = WarmTheme.SectionTitle,
            ForeColor = WarmTheme.PrimaryDark,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 0);
        texts.Controls.Add(new Label
        {
            Text = "Учёт хлеба на витрине · практическая работа по программированию (2 курс)",
            Font = WarmTheme.Small,
            ForeColor = WarmTheme.Muted,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 1);
        brand.Controls.Add(texts, 1, 0);
        return brand;
    }

    private static TableLayoutPanel BuildLayers()
    {
        var layers = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        layers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        layers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28));
        layers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        layers.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28));
        layers.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        layers.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layers.Controls.Add(CreateLayer("Представление", "WinForms + Консоль", WarmTheme.Accent), 0, 0);
        layers.Controls.Add(CreateArrow(), 1, 0);
        layers.Controls.Add(CreateLayer("Logic", "CRUD и бизнес-функции", WarmTheme.Primary), 2, 0);
        layers.Controls.Add(CreateArrow(), 3, 0);
        layers.Controls.Add(CreateLayer("Модель", "Bread · Water · правила", WarmTheme.Fresh), 4, 0);
        return layers;
    }

    private static Label CreateArrow() => new()
    {
        Text = "→",
        Font = new Font("Segoe UI", 14f, FontStyle.Bold),
        ForeColor = WarmTheme.Primary,
        BackColor = WarmTheme.Surface,
        Dock = DockStyle.Fill,
        TextAlign = ContentAlignment.MiddleCenter,
        AutoSize = false,
        UseMnemonic = false
    };

    private static RoundedPanel CreateLayer(string title, string subtitle, Color accent)
    {
        var box = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmUi.Tint(accent, 0.88f),
            BorderColor = WarmUi.Tint(accent, 0.62f),
            CornerRadius = 12,
            Padding = new Padding(8, 6, 8, 6),
            Margin = new Padding(0, 3, 0, 3)
        };
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = box.BackColor,
            Margin = new Padding(0)
        };
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        grid.Controls.Add(new Label
        {
            Text = title,
            Font = WarmTheme.SmallBold,
            ForeColor = WarmUi.Mix(accent, Color.Black, 0.25f),
            BackColor = box.BackColor,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomCenter,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 0);
        grid.Controls.Add(new Label
        {
            Text = subtitle,
            Font = WarmTheme.Small,
            ForeColor = WarmUi.Mix(accent, Color.Black, 0.35f),
            BackColor = box.BackColor,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopCenter,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 1);
        box.Controls.Add(grid);
        return box;
    }
}
