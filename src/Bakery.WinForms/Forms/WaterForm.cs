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
        DoubleBuffered = true;
        BackColor = WarmTheme.Bg;
        ForeColor = WarmTheme.Text;
        Font = WarmTheme.Body;
        Text = "Новая вода — каталог";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(580, 566);

        ConfigureControls();
        BuildBody();
        BuildFooter();
        WarmUi.AddDialogHeader(this, "≈", "Новая вода",
            "Каталог воды · пополнение справочника исходного сырья");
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

    private void BuildFooter()
    {
        var okButton = WarmUi.PrimaryButton("Добавить в каталог", 186);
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
            ("Источник", _sourceBox),
            ("pH (0–14)", _phBox),
            ("Жёсткость, мг-экв/л", _hardnessBox),
            ("Температура, °C", _temperatureBox),
            ("Цена за литр, руб.", _priceBox),
            ("Производитель", _manufacturerBox)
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
