using Bakery.BusinessLogic;
using Bakery.Model.Common;
using Bakery.Model.Models;

namespace Bakery.WinForms;

/// <summary>
/// Окно создания/изменения хлеба (сущность «Хлеб»).
/// Введённые значения проверяются правилами предметной области до закрытия окна.
/// </summary>
public sealed class BreadForm : Form
{
    private sealed record QualityItem(BreadQuality Value, string Text)
    {
        public override string ToString() => Text;
    }

    private readonly Bread? _original;

    private readonly TextBox _nameBox = new();
    private readonly ComboBox _waterBox = new();
    private readonly NumericUpDown _weightBox = new();
    private readonly NumericUpDown _priceBox = new();
    private readonly DateTimePicker _bakedAtPicker = new();
    private readonly NumericUpDown _shelfLifeBox = new();
    private readonly ComboBox _qualityBox = new();

    public BreadForm(Logic logic, Bread? original)
    {
        _original = original;
        DoubleBuffered = true;
        BackColor = WarmTheme.Bg;
        ForeColor = WarmTheme.Text;
        Font = WarmTheme.Body;
        Text = original is null ? "Новый хлеб — создание сущности" : $"Изменение хлеба «{original.Name}»";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(580, 566);

        ConfigureControls(logic);
        BuildBody();
        BuildFooter();
        WarmUi.AddDialogHeader(this,
            original is null ? "+" : "✎",
            original is null ? "Новый хлеб" : "Изменение хлеба",
            "Правила предметной области проверяются до сохранения");

        if (original is not null)
            LoadValues(original);
    }

    public string BreadName => _nameBox.Text.Trim();
    public Water Water => (Water)_waterBox.SelectedItem!;
    public double WeightGrams => (double)_weightBox.Value;
    public decimal PriceRub => _priceBox.Value;
    public DateTime BakedAt => _bakedAtPicker.Value.ToUniversalTime();
    public int ShelfLifeDays => (int)_shelfLifeBox.Value;
    public BreadQuality Quality => ((QualityItem)_qualityBox.SelectedItem!).Value;

    private void ConfigureControls(Logic logic)
    {
        var waters = logic.Waters.ToList();
        if (_original is not null && !waters.Contains(_original.Water))
            waters.Add(_original.Water);
        _waterBox.DataSource = waters;
        _waterBox.DisplayMember = nameof(Water.Name);
        _waterBox.DropDownStyle = ComboBoxStyle.DropDownList;

        _qualityBox.DataSource = Enum.GetValues<BreadQuality>()
            .Select(q => new QualityItem(q, q.ToDisplayString()))
            .ToList();
        _qualityBox.DropDownStyle = ComboBoxStyle.DropDownList;

        _weightBox.Minimum = 1;
        _weightBox.Maximum = 10_000;
        _weightBox.DecimalPlaces = 0;
        _weightBox.Value = 400;

        _priceBox.Minimum = 0;
        _priceBox.Maximum = 1_000_000;
        _priceBox.DecimalPlaces = 2;
        _priceBox.Value = 50;

        _bakedAtPicker.Format = DateTimePickerFormat.Short;
        _bakedAtPicker.Value = DateTime.Now;

        _shelfLifeBox.Minimum = 1;
        _shelfLifeBox.Maximum = 30;
        _shelfLifeBox.DecimalPlaces = 0;
        _shelfLifeBox.Value = 3;
    }

    private void LoadValues(Bread original)
    {
        _nameBox.Text = original.Name;
        _waterBox.SelectedItem = ((List<Water>)_waterBox.DataSource!).FirstOrDefault(w => w == original.Water);
        _weightBox.Value = (decimal)original.WeightGrams;
        _priceBox.Value = original.PriceRub;
        _bakedAtPicker.Value = original.BakedAt.ToLocalTime();
        _shelfLifeBox.Value = original.ShelfLifeDays;
        _qualityBox.SelectedItem = ((List<QualityItem>)_qualityBox.DataSource!).First(q => q.Value == original.Quality);
    }

    private void BuildFooter()
    {
        var okButton = WarmUi.PrimaryButton("Сохранить", 138);
        okButton.Click += OnOkClicked;
        var cancelButton = WarmUi.SecondaryButton("Отмена", 116);
        cancelButton.DialogResult = DialogResult.Cancel;
        WarmUi.AddFooter(this, okButton, cancelButton);
        AcceptButton = okButton;
        CancelButton = cancelButton;
    }

    private void BuildBody()
    {
        var body = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Bg,
            Padding = new Padding(20, 14, 20, 10)
        };
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Surface,
            BorderColor = WarmTheme.Border,
            CornerRadius = 16,
            Padding = new Padding(18, 12, 18, 12)
        };
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 7,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 196));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var rows = new (string Label, Control Input)[]
        {
            ("Название", _nameBox),
            ("Вода (свойство-сущность)", _waterBox),
            ("Масса, г", _weightBox),
            ("Цена, руб.", _priceBox),
            ("Выпечен", _bakedAtPicker),
            ("Срок годности, сут.", _shelfLifeBox),
            ("Качество", _qualityBox)
        };

        for (var i = 0; i < rows.Length; i++)
        {
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows.Length));
            var label = new Label
            {
                Text = rows[i].Label,
                Font = WarmTheme.BodyBold,
                ForeColor = WarmTheme.PrimaryDark,
                BackColor = WarmTheme.Surface,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0),
                UseMnemonic = false
            };
            var host = new InputHost(rows[i].Input, 36)
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Width = 300
            };
            table.Controls.Add(label, 0, i);
            table.Controls.Add(host, 1, i);
        }

        card.Controls.Add(table);
        body.Controls.Add(card);
        Controls.Add(body);
    }

    /// <summary>Проверяет введённые данные правилами предметной области до закрытия окна.</summary>
    private void OnOkClicked(object? sender, EventArgs e)
    {
        try
        {
            _ = new Bread(
                _original?.Id ?? Guid.NewGuid(),
                _original?.CreatedAt ?? DateTime.UtcNow,
                BreadName, Water, WeightGrams, PriceRub, BakedAt, ShelfLifeDays, Quality);
        }
        catch (DomainException ex)
        {
            MessageBox.Show(this, ex.Message, "Проверьте данные",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}
