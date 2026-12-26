using Bakery.Model.Common;
using Bakery.Model.Models;

namespace Bakery.WinForms;

/// <summary>Окно добавления воды в каталог (сущность «Вода»).</summary>
public sealed class WaterForm : Form
{
    private sealed record SourceItem(WaterSource Value, string Text)
    {
        public override string ToString() => Text;
    }

    private readonly TextBox _nameBox = new();
    private readonly ComboBox _sourceBox = new();
    private readonly NumericUpDown _phBox = new();
    private readonly NumericUpDown _hardnessBox = new();
    private readonly NumericUpDown _temperatureBox = new();
    private readonly NumericUpDown _priceBox = new();
    private readonly TextBox _manufacturerBox = new();

    public WaterForm()
    {
        Text = "Новая вода — каталог";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 410);

        ConfigureControls();
        BuildLayout();
    }

    public string WaterName => _nameBox.Text.Trim();
    public WaterSource Source => ((SourceItem)_sourceBox.SelectedItem!).Value;
    public double Ph => (double)_phBox.Value;
    public double HardnessMgEqL => (double)_hardnessBox.Value;
    public double TemperatureC => (double)_temperatureBox.Value;
    public decimal PricePerLiter => _priceBox.Value;
    public string Manufacturer => _manufacturerBox.Text.Trim();

    private void ConfigureControls()
    {
        _sourceBox.DataSource = Enum.GetValues<WaterSource>()
            .Where(s => s != WaterSource.NotSpecified)
            .Select(s => new SourceItem(s, s.ToDisplayString()))
            .ToList();
        _sourceBox.DropDownStyle = ComboBoxStyle.DropDownList;

        _phBox.Minimum = 0;
        _phBox.Maximum = 14;
        _phBox.DecimalPlaces = 1;
        _phBox.Value = 7.0m;

        _hardnessBox.Minimum = 0;
        _hardnessBox.Maximum = 100;
        _hardnessBox.DecimalPlaces = 1;
        _hardnessBox.Value = 4.0m;

        _temperatureBox.Minimum = -100;
        _temperatureBox.Maximum = 100;
        _temperatureBox.DecimalPlaces = 1;
        _temperatureBox.Value = 10.0m;

        _priceBox.Minimum = 0;
        _priceBox.Maximum = 100_000;
        _priceBox.DecimalPlaces = 2;
        _priceBox.Value = 1.00m;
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
            ("Источник:", _sourceBox),
            ("pH (0–14):", _phBox),
            ("Жёсткость, мг-экв/л:", _hardnessBox),
            ("Температура, °C:", _temperatureBox),
            ("Цена за литр, руб:", _priceBox),
            ("Производитель:", _manufacturerBox)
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

    private void OnOkClicked(object? sender, EventArgs e)
    {
        try
        {
            _ = new Water(WaterName, Source, Ph, HardnessMgEqL, TemperatureC, PricePerLiter, Manufacturer);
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
