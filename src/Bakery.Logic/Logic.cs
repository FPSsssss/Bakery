using System.Text.Json;
using Bakery.Model.Common;
using Bakery.Model.Models;

namespace Bakery.BusinessLogic;

/// <summary>
/// ЕДИНЫЙ класс бизнес-логики (слой Logic по рис. 1 задания).
/// И консольное приложение, и многооконное приложение WinForms обращаются ТОЛЬКО
/// к этому классу — представления никогда не работают с данными напрямую.
/// </summary>
public sealed class Logic
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly List<Bread> _breads = new();
    private readonly List<Water> _waters = new();
    private readonly string _storageFilePath;

    public Logic(string storageFilePath)
    {
        if (string.IsNullOrWhiteSpace(storageFilePath))
            throw new ArgumentException("Путь к файлу хранилища не указан.", nameof(storageFilePath));
        _storageFilePath = storageFilePath;
        SeedWaterCatalog();
    }

    /// <summary>Витрина: весь хлеб (только для чтения).</summary>
    public IReadOnlyList<Bread> Breads => _breads.AsReadOnly();

    /// <summary>Каталог доступной воды (только для чтения).</summary>
    public IReadOnlyList<Water> Waters => _waters.AsReadOnly();

    /// <summary>Путь к JSON-файлу хранилища.</summary>
    public string StorageFilePath => _storageFilePath;

    /// <summary>Количество позиций на витрине.</summary>
    public int Count => _breads.Count;

    /// <summary>События коллекции — нужны уровню представления для обновления интерфейса.</summary>
    public event EventHandler<BreadChangedEventArgs>? BreadAdded;
    public event EventHandler<BreadChangedEventArgs>? BreadUpdated;
    public event EventHandler<BreadChangedEventArgs>? BreadDeleted;

    // ═══════════════════════ Каталог воды ═══════════════════════

    private void SeedWaterCatalog()
    {
        _waters.Add(new Water("Родниковая «Ключ»", WaterSource.Spring, 7.2, 3.5, 8.0, 4.50m, "ООО «Родник»"));
        _waters.Add(new Water("Артезианская «Глубинка»", WaterSource.Artesian, 6.8, 2.1, 7.0, 12.00m, "ЗАО «Артезиан»"));
        _waters.Add(new Water("Водопроводная очищенная", WaterSource.Tap, 7.0, 5.2, 10.0, 0.15m, "Горводоканал"));
        _waters.Add(new Water("Фильтрованная «Домашняя»", WaterSource.Filtered, 7.1, 4.0, 12.0, 0.80m, "ООО «Фильтр»"));
        _waters.Add(new Water("Техническая жёсткая", WaterSource.Tap, 8.9, 12.4, 14.0, 0.05m, "ТехВодРесурс"));
    }

    /// <summary>Добавление воды в каталог (с проверкой на дубликат названия).</summary>
    public Water CreateWater(string name, WaterSource source, double ph, double hardnessMgEqL,
        double temperatureC, decimal pricePerLiter, string manufacturer)
    {
        var water = new Water(name, source, ph, hardnessMgEqL, temperatureC, pricePerLiter, manufacturer);
        if (_waters.Any(w => string.Equals(w.Name, water.Name, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"Вода с названием «{water.Name}» уже есть в каталоге.");
        _waters.Add(water);
        return water;
    }

    /// <summary>Поиск воды в каталоге по названию.</summary>
    public Water? ReadWater(string name) =>
        _waters.FirstOrDefault(w => string.Equals(w.Name, name, StringComparison.OrdinalIgnoreCase));

    // ═══════════════════════ CRUD сущности «Хлеб» ═══════════════════════

    /// <summary>Бизнес-функция «Создание сущности».</summary>
    public Bread CreateBread(string name, Water water, double weightGrams, decimal priceRub,
        DateTime bakedAt, int shelfLifeDays, BreadQuality quality)
    {
        var bread = new Bread(name, water, weightGrams, priceRub, bakedAt, shelfLifeDays, quality);
        if (_breads.Any(b => string.Equals(b.Name, bread.Name, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"Хлеб с названием «{bread.Name}» уже есть на витрине.");
        _breads.Add(bread);
        BreadAdded?.Invoke(this, new BreadChangedEventArgs(bread));
        return bread;
    }

    /// <summary>Бизнес-функция «Чтение сущности»: по идентификатору.</summary>
    public Bread? ReadBread(Guid id) => _breads.FirstOrDefault(b => b.Id == id);

    /// <summary>Бизнес-функция «Чтение сущности»: по названию.</summary>
    public Bread? ReadBread(string name) =>
        _breads.FirstOrDefault(b => string.Equals(b.Name, name, StringComparison.OrdinalIgnoreCase));

    /// <summary>Бизнес-функция «Изменение сущности»: замена по идентификатору.</summary>
    public void UpdateBread(Bread updated)
    {
        ArgumentNullException.ThrowIfNull(updated);
        var index = _breads.FindIndex(b => b.Id == updated.Id);
        if (index < 0)
            throw new DomainException($"Хлеб с id {updated.Id} не найден — изменение невозможно.");
        _breads[index] = updated;
        BreadUpdated?.Invoke(this, new BreadChangedEventArgs(updated));
    }

    /// <summary>Бизнес-функция «Изменение сущности»: по идентификатору с новыми значениями полей.</summary>
    public Bread? UpdateBread(Guid id, string name, Water water, double weightGrams, decimal priceRub,
        DateTime bakedAt, int shelfLifeDays, BreadQuality quality)
    {
        var existing = ReadBread(id);
        if (existing is null)
            throw new DomainException($"Хлеб с id {id} не найден — изменение невозможно.");
        var updated = new Bread(existing.Id, existing.CreatedAt, name, water, weightGrams, priceRub,
            bakedAt, shelfLifeDays, quality);
        UpdateBread(updated);
        return updated;
    }

    /// <summary>Бизнес-функция «Удаление сущности»: по идентификатору.</summary>
    public bool DeleteBread(Guid id)
    {
        var index = _breads.FindIndex(b => b.Id == id);
        if (index < 0)
            return false;
        var removed = _breads[index];
        _breads.RemoveAt(index);
        BreadDeleted?.Invoke(this, new BreadChangedEventArgs(removed));
        return true;
    }

    /// <summary>Бизнес-функция «Удаление сущности»: по названию.</summary>
    public bool DeleteBread(string name)
    {
        var bread = ReadBread(name);
        return bread is not null && DeleteBread(bread.Id);
    }

    // ═══════════════════════ Бизнес-функции, зависящие от сущности ═══════════════════════

    /// <summary>
    /// Бизнес-функция 1: группировка хлеба по источнику воды —
    /// аналог «группировки студентов по специальностям» из примера задания.
    /// Группировка возможна именно потому, что у хлеба есть свойство-сущность Water.
    /// </summary>
    public Dictionary<WaterSource, List<Bread>> GroupBreadsByWaterSource()
    {
        var groups = _breads
            .GroupBy(b => b.Water.Source)
            .ToDictionary(g => g.Key, g => g.OrderBy(b => b.Name, StringComparer.OrdinalIgnoreCase).ToList());

        foreach (var source in Enum.GetValues<WaterSource>())
            groups.TryAdd(source, new List<Bread>());

        return groups;
    }

    /// <summary>Бизнес-функция 2: список просроченного хлеба на заданный момент времени.</summary>
    public List<Bread> GetExpiredBreads(DateTime moment) =>
        _breads.Where(b => b.IsExpiredAt(moment)).OrderBy(b => b.ExpirationDate).ToList();

    /// <summary>Бизнес-функция 3 (дополнительная): весь хлеб, замешанный на конкретной воде.</summary>
    public List<Bread> GetBreadsByWater(string waterName) =>
        _breads.Where(b => string.Equals(b.Water.Name, waterName, StringComparison.OrdinalIgnoreCase)).ToList();

    // ═══════════════════════ Статистика (LINQ) ═══════════════════════

    public decimal AveragePrice() => _breads.Count == 0 ? 0m : _breads.Average(b => b.PriceRub);

    public decimal TotalCost() => _breads.Sum(b => b.PriceRub);

    public Bread? MostExpensive() => _breads.OrderByDescending(b => b.PriceRub).FirstOrDefault();

    public int CountFresh(DateTime moment) => _breads.Count(b => b.IsFreshAt(moment));

    public int CountExpired(DateTime moment) => _breads.Count(b => b.IsExpiredAt(moment));

    public IReadOnlyList<Bread> SortedByPriceDescending() =>
        _breads.OrderByDescending(b => b.PriceRub).ToList();

    // ═══════════════════════ Сохранение и загрузка (JSON) ═══════════════════════

    /// <summary>Сохраняет витрину в JSON-файл.</summary>
    public void SaveToJson()
    {
        var json = JsonSerializer.Serialize(_breads, JsonOptions);
        File.WriteAllText(_storageFilePath, json);
    }

    /// <summary>Загружает витрину из JSON-файла (файл должен существовать).</summary>
    public void LoadFromJson()
    {
        if (!File.Exists(_storageFilePath))
            throw new DomainException($"Файл «{_storageFilePath}» не найден.");
        var json = File.ReadAllText(_storageFilePath);
        var loaded = string.IsNullOrWhiteSpace(json)
            ? new List<Bread>()
            : JsonSerializer.Deserialize<List<Bread>>(json, JsonOptions) ?? new List<Bread>();
        _breads.Clear();
        _breads.AddRange(loaded);
    }

    /// <summary>Очистка витрины.</summary>
    public void Clear() => _breads.Clear();

    // ═══════════════════════ Демо-данные ═══════════════════════

    /// <summary>Наполняет витрину демонстрационными данными (только если витрина пуста).</summary>
    public void SeedDemoData()
    {
        if (_breads.Count > 0)
            return;

        CreateBread("Батон нарезной", _waters[0], 400, 59.90m, DateTime.UtcNow.AddHours(-5), 3, BreadQuality.Good);
        CreateBread("Каравай праздничный", _waters[1], 900, 149.00m, DateTime.UtcNow.AddHours(-2), 4, BreadQuality.Excellent);
        CreateBread("Хлеб ржаной «Бородинский»", _waters[1], 450, 64.50m, DateTime.UtcNow.AddDays(-4), 3, BreadQuality.Good);
        CreateBread("Багет французский", _waters[0], 250, 39.90m, DateTime.UtcNow.AddHours(-1), 2, BreadQuality.NotEvaluated);
    }
}
