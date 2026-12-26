using System.ComponentModel;
using Bakery.BusinessLogic;
using Bakery.Model.Common;
using Bakery.Model.Models;

namespace Bakery.WinForms;

/// <summary>
/// Главное окно многооконного приложения WinForms (уровень Presentation, вариант 1 по заданию).
/// Все операции выполняются ТОЛЬКО через класс Logic — прямой работы с данными нет.
/// </summary>
public sealed class MainForm : Form
{
    private readonly Logic _logic;
    private readonly DataGridView _grid = new();
    private readonly ToolStripStatusLabel _statusLabel = new();

    public MainForm()
    {
        Text = "Пекарня «Золотая корочка» — учёт хлеба";
        Width = 1000;
        Height = 620;
        MinimumSize = new Size(780, 420);
        StartPosition = FormStartPosition.CenterScreen;

        _logic = new Logic(Path.Combine(AppContext.BaseDirectory, "bakery.json"));
        _logic.BreadAdded += (_, _) => RefreshGrid();
        _logic.BreadUpdated += (_, _) => RefreshGrid();
        _logic.BreadDeleted += (_, _) => RefreshGrid();

        BuildMenu();
        BuildToolbar();
        BuildStatusBar();
        BuildGrid();

        try
        {
            _logic.SeedDemoData();
        }
        catch (DomainException ex)
        {
            ShowDomainError(ex);
        }

        RefreshGrid();
    }

    private void BuildMenu()
    {
        var menu = new MenuStrip();

        var fileMenu = new ToolStripMenuItem("Файл");
        fileMenu.DropDownItems.Add("Сохранить витрину в JSON", null, (_, _) => SaveToJson());
        fileMenu.DropDownItems.Add("Загрузить витрину из JSON", null, (_, _) => LoadFromJson());
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add("Выход", null, (_, _) => Close());

        var reportMenu = new ToolStripMenuItem("Отчёты");
        reportMenu.DropDownItems.Add("Группировка по источнику воды", null, (_, _) => ShowGroups());
        reportMenu.DropDownItems.Add("Просроченный хлеб", null, (_, _) => ShowExpired());
        reportMenu.DropDownItems.Add("Статистика витрины", null, (_, _) => ShowStatistics());

        var helpMenu = new ToolStripMenuItem("Справка");
        helpMenu.DropDownItems.Add("О программе", null, (_, _) => new AboutForm().ShowDialog(this));

        menu.Items.Add(fileMenu);
        menu.Items.Add(reportMenu);
        menu.Items.Add(helpMenu);

        MainMenuStrip = menu;
        Controls.Add(menu);
    }

    private void BuildToolbar()
    {
        var toolbar = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden };
        toolbar.Items.Add(new ToolStripButton("Добавить", null, (_, _) => AddBread()) { ToolTipText = "Создать хлеб" });
        toolbar.Items.Add(new ToolStripButton("Изменить", null, (_, _) => EditBread()) { ToolTipText = "Изменить выбранный хлеб" });
        toolbar.Items.Add(new ToolStripButton("Удалить", null, (_, _) => DeleteBread()) { ToolTipText = "Удалить выбранный хлеб" });
        toolbar.Items.Add(new ToolStripSeparator());
        toolbar.Items.Add(new ToolStripButton("Вода…", null, (_, _) => ManageWater()) { ToolTipText = "Добавить воду в каталог" });
        toolbar.Items.Add(new ToolStripButton("Обновить", null, (_, _) => RefreshGrid()) { ToolTipText = "Обновить таблицу" });
        Controls.Add(toolbar);
    }

    private void BuildStatusBar()
    {
        var status = new StatusStrip();
        status.Items.Add(_statusLabel);
        Controls.Add(status);
    }

    private void BuildGrid()
    {
        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoGenerateColumns = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.RowHeadersVisible = false;

        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Название", DataPropertyName = nameof(Bread.Name), FillWeight = 130 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Масса, г", DataPropertyName = nameof(Bread.WeightGrams), FillWeight = 70 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена, ₽", DataPropertyName = nameof(Bread.PriceRub), FillWeight = 60 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Цена/кг, ₽", DataPropertyName = nameof(Bread.PricePerKg), FillWeight = 70 });

        var bakedColumn = new DataGridViewTextBoxColumn
        {
            HeaderText = "Выпечен",
            DataPropertyName = nameof(Bread.BakedAt),
            FillWeight = 100
        };
        bakedColumn.DefaultCellStyle.Format = "g";
        _grid.Columns.Add(bakedColumn);

        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Годен, сут.", DataPropertyName = nameof(Bread.ShelfLifeDays), FillWeight = 60 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Качество", DataPropertyName = nameof(Bread.QualityText), FillWeight = 90 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Вода", DataPropertyName = nameof(Bread.WaterName), FillWeight = 110 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Источник воды", DataPropertyName = nameof(Bread.WaterSourceText), FillWeight = 90 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "pH воды", DataPropertyName = nameof(Bread.WaterPh), FillWeight = 55 });
        _grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", DataPropertyName = nameof(Bread.StatusText), FillWeight = 60 });

        _grid.DoubleClick += (_, _) => EditBread();
        Controls.Add(_grid);
    }

    private void RefreshGrid()
    {
        _grid.DataSource = null;
        _grid.DataSource = new BindingList<Bread>(_logic.Breads.ToList());
        var now = DateTime.UtcNow;
        _statusLabel.Text =
            $"Позиций: {_logic.Count} | Свежих: {_logic.CountFresh(now)} | Просрочено: {_logic.CountExpired(now)} | Файл: {_logic.StorageFilePath}";
    }

    private void AddBread()
    {
        using var dialog = new BreadForm(_logic, null);
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var bread = _logic.CreateBread(dialog.BreadName, dialog.Water, dialog.WeightGrams,
                dialog.PriceRub, dialog.BakedAt, dialog.ShelfLifeDays, dialog.Quality);
            _statusLabel.Text = $"Добавлен хлеб: {bread}";
        }
        catch (DomainException ex)
        {
            ShowDomainError(ex);
        }
    }

    private void EditBread()
    {
        var bread = SelectedBread();
        if (bread is null)
        {
            MessageBox.Show(this, "Выберите хлеб в таблице.", "Изменение",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new BreadForm(_logic, bread);
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var updated = _logic.UpdateBread(bread.Id, dialog.BreadName, dialog.Water,
                dialog.WeightGrams, dialog.PriceRub, dialog.BakedAt, dialog.ShelfLifeDays, dialog.Quality);
            _statusLabel.Text = $"Изменён хлеб: {updated}";
        }
        catch (DomainException ex)
        {
            ShowDomainError(ex);
        }
    }

    private void DeleteBread()
    {
        var bread = SelectedBread();
        if (bread is null)
        {
            MessageBox.Show(this, "Выберите хлеб в таблице.", "Удаление",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var answer = MessageBox.Show(this, $"Удалить хлеб «{bread.Name}» с витрины?", "Подтверждение удаления",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes)
            return;

        _logic.DeleteBread(bread.Id);
        _statusLabel.Text = $"Удалён хлеб «{bread.Name}».";
    }

    private void ManageWater()
    {
        using var dialog = new WaterForm();
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            var water = _logic.CreateWater(dialog.WaterName, dialog.Source, dialog.Ph,
                dialog.HardnessMgEqL, dialog.TemperatureC, dialog.PricePerLiter, dialog.Manufacturer);
            _statusLabel.Text = $"В каталог добавлена вода: {water}";
        }
        catch (DomainException ex)
        {
            ShowDomainError(ex);
        }
    }

    private void ShowGroups()
    {
        using var form = new GroupForm(_logic);
        form.ShowDialog(this);
    }

    private void ShowExpired()
    {
        using var form = new ExpiredForm(_logic);
        form.ShowDialog(this);
    }

    private void ShowStatistics()
    {
        using var form = new StatisticsForm(_logic);
        form.ShowDialog(this);
    }

    private void SaveToJson()
    {
        try
        {
            _logic.SaveToJson();
            _statusLabel.Text = $"Витрина сохранена: {_logic.StorageFilePath}";
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка сохранения",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadFromJson()
    {
        try
        {
            _logic.LoadFromJson();
            RefreshGrid();
            _statusLabel.Text = "Витрина загружена из JSON.";
        }
        catch (DomainException ex)
        {
            ShowDomainError(ex);
        }
    }

    private Bread? SelectedBread() => _grid.CurrentRow?.DataBoundItem as Bread;

    private void ShowDomainError(DomainException ex) =>
        MessageBox.Show(this, ex.Message, "Нарушено правило предметной области",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
