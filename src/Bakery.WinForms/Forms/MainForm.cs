using System.ComponentModel;
using Bakery.BusinessLogic;
using Bakery.Model.Common;
using Bakery.Model.Models;

namespace Bakery.WinForms;

/// <summary>
/// Главное окно многооконного приложения WinForms (уровень Presentation).
/// Все операции выполняются ТОЛЬКО через класс Logic — прямой работы с данными нет.
/// Оформление: тёплая «пекарная» палитра, градиентный баннер и карточки показателей.
/// </summary>
public sealed class MainForm : Form
{
    private readonly Logic _logic;
    private readonly DataGridView _grid = new();
    private readonly ToolStripStatusLabel _statusLabel = new();
    private readonly ToolStripStatusLabel _storageLabel = new();

    private readonly StatCard _countCard = new("▦", "Позиций на витрине", WarmTheme.Primary);
    private readonly StatCard _freshCard = new("✓", "Свежих", WarmTheme.Fresh);
    private readonly StatCard _expiredCard = new("!", "Просрочено", WarmTheme.Danger);
    private readonly StatCard _costCard = new("₽", "Стоимость витрины", WarmTheme.AccentDark);

    public MainForm()
    {
        DoubleBuffered = true;
        BackColor = WarmTheme.Bg;
        ForeColor = WarmTheme.Text;
        Font = WarmTheme.Body;
        Text = "Пекарня «Золотая корочка» — учёт хлеба";
        ClientSize = new Size(1180, 740);
        MinimumSize = new Size(980, 620);
        StartPosition = FormStartPosition.CenterScreen;

        _logic = new Logic(Path.Combine(AppContext.BaseDirectory, "bakery.json"));
        _logic.BreadAdded += (_, _) => RefreshGrid();
        _logic.BreadUpdated += (_, _) => RefreshGrid();
        _logic.BreadDeleted += (_, _) => RefreshGrid();

        BuildContent();
        BuildStatusBar();
        BuildStats();
        BuildToolbar();
        BuildHero();
        BuildMenu();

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
        var menu = new MenuStrip
        {
            BackColor = WarmTheme.PrimaryDark,
            ForeColor = WarmTheme.OnHeader,
            Font = WarmTheme.BodyBold,
            Renderer = new WarmMenuRenderer(),
            Padding = new Padding(12, 4, 0, 4),
            AutoSize = true
        };

        var fileMenu = new ToolStripMenuItem("Файл") { ForeColor = WarmTheme.OnHeader, Padding = new Padding(8, 3, 8, 3) };
        fileMenu.DropDownItems.Add(MenuItem("Сохранить витрину в JSON", Keys.Control | Keys.S, (_, _) => SaveToJson()));
        fileMenu.DropDownItems.Add(MenuItem("Загрузить витрину из JSON", Keys.Control | Keys.O, (_, _) => LoadFromJson()));
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        fileMenu.DropDownItems.Add(MenuItem("Выход", Keys.None, (_, _) => Close()));

        var reportMenu = new ToolStripMenuItem("Отчёты") { ForeColor = WarmTheme.OnHeader, Padding = new Padding(8, 3, 8, 3) };
        reportMenu.DropDownItems.Add(MenuItem("Группировка по источнику воды", Keys.None, (_, _) => ShowGroups()));
        reportMenu.DropDownItems.Add(MenuItem("Просроченный хлеб", Keys.None, (_, _) => ShowExpired()));
        reportMenu.DropDownItems.Add(MenuItem("Статистика витрины", Keys.None, (_, _) => ShowStatistics()));

        var helpMenu = new ToolStripMenuItem("Справка") { ForeColor = WarmTheme.OnHeader, Padding = new Padding(8, 3, 8, 3) };
        helpMenu.DropDownItems.Add(MenuItem("О программе", Keys.None, (_, _) => new AboutForm().ShowDialog(this)));

        menu.Items.Add(fileMenu);
        menu.Items.Add(reportMenu);
        menu.Items.Add(helpMenu);

        MainMenuStrip = menu;
        Controls.Add(menu);
    }

    private static ToolStripMenuItem MenuItem(string text, Keys shortcut, EventHandler handler) => new(text, null, handler)
    {
        ShortcutKeys = shortcut,
        ShowShortcutKeys = shortcut != Keys.None,
        ForeColor = WarmTheme.Text,
        BackColor = WarmTheme.Surface,
        Font = WarmTheme.Body,
        Padding = new Padding(4, 5, 10, 5),
        Margin = new Padding(2, 0, 2, 0)
    };

    private void BuildHero()
    {
        var hero = new GradientPanel
        {
            Dock = DockStyle.Top,
            Height = 112,
            ColorFrom = WarmTheme.HeaderFrom,
            ColorTo = WarmTheme.HeaderTo,
            Padding = new Padding(24, 15, 24, 13)
        };
        WarmUi.AddDecorCircles(hero);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 276));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var titles = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        titles.RowStyles.Add(new RowStyle(SizeType.Percent, 62));
        titles.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
        titles.Controls.Add(new Label
        {
            Text = "Пекарня «Золотая корочка»",
            Font = WarmTheme.Title,
            ForeColor = WarmTheme.OnHeader,
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 0);
        titles.Controls.Add(new Label
        {
            Text = "Витрина свежего хлеба · учёт, качество и сроки годности",
            Font = WarmTheme.Body,
            ForeColor = WarmTheme.OnHeaderMuted,
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 1);

        var brand = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72));
        brand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        brand.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        brand.Controls.Add(new PillLabel
        {
            AutoSize = false,
            Size = new Size(56, 56),
            Radius = 28,
            BackColor = WarmTheme.Accent,
            ForeColor = WarmTheme.PrimaryDark,
            Font = WarmTheme.Monogram,
            Text = "ЗК",
            TextAlign = ContentAlignment.MiddleCenter,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 16, 0)
        }, 0, 0);

        var brandTexts = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        brandTexts.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        brandTexts.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        brandTexts.Controls.Add(new Label
        {
            Text = "Практическая работа №1",
            Font = WarmTheme.BodyBold,
            ForeColor = WarmTheme.OnHeader,
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.BottomLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 0);
        brandTexts.Controls.Add(new Label
        {
            Text = "JSON-хранилище · 3 слоя",
            Font = WarmTheme.Small,
            ForeColor = WarmTheme.OnHeaderMuted,
            BackColor = Color.Transparent,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 1);
        brand.Controls.Add(brandTexts, 1, 0);

        layout.Controls.Add(titles, 0, 0);
        layout.Controls.Add(brand, 1, 0);
        hero.Controls.Add(layout);
        Controls.Add(hero);
    }

    private void BuildToolbar()
    {
        var bar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            BackColor = WarmTheme.Bg,
            Padding = new Padding(22, 10, 22, 6)
        };
        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0)
        };

        var addButton = WarmUi.PrimaryButton("+  Добавить хлеб", 176);
        addButton.Click += (_, _) => AddBread();
        var editButton = WarmUi.SecondaryButton("✎  Изменить", 134);
        editButton.Click += (_, _) => EditBread();
        var deleteButton = WarmUi.DangerButton("✕  Удалить", 126);
        deleteButton.Click += (_, _) => DeleteBread();
        var separator = new Panel
        {
            Width = 1,
            Height = 26,
            BackColor = WarmTheme.Border,
            Margin = new Padding(6, 6, 12, 0)
        };
        var waterButton = WarmUi.SecondaryButton("≈  Вода…", 118);
        waterButton.Click += (_, _) => ManageWater();
        var refreshButton = WarmUi.SecondaryButton("↻  Обновить", 134);
        refreshButton.Click += (_, _) => RefreshGrid();

        flow.Controls.Add(addButton);
        flow.Controls.Add(editButton);
        flow.Controls.Add(deleteButton);
        flow.Controls.Add(separator);
        flow.Controls.Add(waterButton);
        flow.Controls.Add(refreshButton);

        bar.Controls.Add(flow);
        Controls.Add(bar);
    }

    private void BuildStats()
    {
        var row = new Panel
        {
            Dock = DockStyle.Top,
            Height = 100,
            BackColor = WarmTheme.Bg,
            Padding = new Padding(22, 4, 22, 12)
        };
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        for (var i = 0; i < 4; i++)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var cards = new[] { _countCard, _freshCard, _expiredCard, _costCard };
        for (var i = 0; i < cards.Length; i++)
        {
            cards[i].Margin = new Padding(0, 0, i == cards.Length - 1 ? 0 : 14, 0);
            grid.Controls.Add(cards[i], i, 0);
        }

        row.Controls.Add(grid);
        Controls.Add(row);
    }

    private void BuildStatusBar()
    {
        var status = new StatusStrip
        {
            BackColor = WarmTheme.PrimaryDark,
            ForeColor = WarmTheme.OnHeader,
            SizingGrip = false,
            Font = WarmTheme.Small,
            Renderer = new WarmMenuRenderer(),
            Padding = new Padding(14, 0, 14, 0),
            AutoSize = true
        };

        _statusLabel.Spring = true;
        _statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        _statusLabel.ForeColor = WarmTheme.OnHeader;
        _statusLabel.Font = WarmTheme.Small;

        _storageLabel.ForeColor = WarmTheme.OnHeaderMuted;
        _storageLabel.Font = WarmTheme.Small;

        status.Items.Add(_statusLabel);
        status.Items.Add(_storageLabel);
        Controls.Add(status);
    }

    private void BuildContent()
    {
        var content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Bg,
            Padding = new Padding(22, 0, 22, 16)
        };
        var card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BackColor = WarmTheme.Surface,
            BorderColor = WarmTheme.Border,
            CornerRadius = 18,
            Padding = new Padding(16, 8, 16, 14)
        };

        var caption = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 40,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = WarmTheme.Surface,
            Margin = new Padding(0)
        };
        caption.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        caption.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        caption.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        caption.Controls.Add(new Label
        {
            Text = "Ассортимент на витрине",
            Font = WarmTheme.SectionTitle,
            ForeColor = WarmTheme.PrimaryDark,
            BackColor = WarmTheme.Surface,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoSize = false,
            UseMnemonic = false
        }, 0, 0);
        caption.Controls.Add(new Label
        {
            Text = "двойной щелчок по строке — редактирование",
            Font = WarmTheme.Small,
            ForeColor = WarmTheme.Muted,
            BackColor = WarmTheme.Surface,
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0, 0, 2, 0),
            UseMnemonic = false
        }, 1, 0);

        WarmUi.StyleGrid(_grid);
        _grid.Columns.Add(WarmUi.GridColumn("Название", nameof(Bread.Name), 191));
        _grid.Columns.Add(WarmUi.GridColumn("Масса, г", nameof(Bread.WeightGrams), 68, numeric: true, format: "F0"));
        _grid.Columns.Add(WarmUi.GridColumn("Цена, ₽", nameof(Bread.PriceRub), 62, numeric: true, format: "N2"));
        _grid.Columns.Add(WarmUi.GridColumn("Цена/кг", nameof(Bread.PricePerKg), 68, numeric: true, format: "N2"));
        _grid.Columns.Add(WarmUi.GridColumn("Выпечен", nameof(Bread.BakedAt), 98, numeric: false, format: "dd.MM HH:mm"));
        _grid.Columns.Add(WarmUi.GridColumn("Срок, сут.", nameof(Bread.ShelfLifeDays), 74, numeric: true));
        _grid.Columns.Add(WarmUi.GridColumn("Качество", nameof(Bread.QualityText), 88));
        _grid.Columns.Add(WarmUi.GridColumn("Вода", nameof(Bread.WaterName), 166));
        _grid.Columns.Add(WarmUi.GridColumn("Источник", nameof(Bread.WaterSourceText), 106));
        _grid.Columns.Add(WarmUi.GridColumn("pH", nameof(Bread.WaterPh), 48, numeric: true, format: "0.0"));
        _grid.Columns.Add(WarmUi.GridColumn("Статус", nameof(Bread.StatusText), 92));
        WarmUi.AttachStatusFormatting(_grid);
        _grid.DoubleClick += (_, _) => EditBread();

        card.Controls.Add(_grid);
        card.Controls.Add(caption);
        content.Controls.Add(card);
        Controls.Add(content);
    }

    private void RefreshGrid()
    {
        _grid.DataSource = null;
        _grid.DataSource = new BindingList<Bread>(_logic.Breads.ToList());

        var now = DateTime.UtcNow;
        var fresh = _logic.CountFresh(now);
        var expired = _logic.CountExpired(now);
        _countCard.Value = _logic.Count.ToString();
        _freshCard.Value = fresh.ToString();
        _expiredCard.Value = expired.ToString();
        _costCard.Value = _logic.TotalCost().ToString("C");
        _statusLabel.Text = $"Позиций: {_logic.Count}   ·   Свежих: {fresh}   ·   Просрочено: {expired}";
        _storageLabel.Text = $"JSON · {_logic.StorageFilePath}";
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
