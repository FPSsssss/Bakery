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

        Text = original is null ? "Новый хлеб — создание сущности" : $"Изменение хлеба «{original.Name}»";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 410);

        ConfigureControls(logic);
        BuildLayout();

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

    private void BuildLayout()
    {
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(12),
            AutoSize = true
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));

        var rows = new (string Label, Control Control)[]
        {
            ("Название:", _nameBox),
            ("Вода (свойство-сущность):", _waterBox),
            ("Масса, г:", _weightBox),
            ("Цена, руб:", _priceBox),
            ("Выпечен:", _bakedAtPicker),
            ("Срок годности, сут.:", _shelfLifeBox),
            ("Качество:", _qualityBox)
        };

        for (var i = 0; i < rows.Length; i++)
        {
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            table.Controls.Add(new Label
            {
                Text = rows[i].Label,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(4, 10, 8, 4)
            }, 0, i);
            rows[i].Control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            rows[i].Control.Margin = new Padding(4, 6, 8, 4);
            table.Controls.Add(rows[i].Control, 1, i);
        }

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(12),
            AutoSize = true
        };
        var cancelButton = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Width = 110 };
        var okButton = new Button { Text = "OK", Width = 110 };
        okButton.Click += OnOkClicked;
        buttons.Controls.Add(okButton);
        buttons.Controls.Add(cancelButton);

        Controls.Add(table);
        Controls.Add(buttons);
        AcceptButton = okButton;
        CancelButton = cancelButton;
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
