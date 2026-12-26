using System.Text.Json.Serialization;
using Bakery.Model.Common;

namespace Bakery.Model.Models;

/// <summary>
/// Сущность «Хлеб» — основная сущность предметной области.
/// ВЫПОЛНЕНИЕ ТРЕБОВАНИЯ «в одной из сущностей должно быть свойство другой сущности»:
/// свойство <see cref="Water"/> имеет тип другой сущности — <see cref="Water"/> (вода,
/// на которой замешан хлеб). Благодаря этому хлеб «знает» о воде всё:
/// её источник, pH, жёсткость и пригодность для выпечки.
/// </summary>
public sealed class Bread : Entity, ICloneable<Bread>, IValidatable
{
    /// <summary>Полный конструктор: используется при создании, клонировании и десериализации из JSON.</summary>
    [JsonConstructor]
    public Bread(Guid id, DateTime createdAt, string name, Water water, double weightGrams,
        decimal priceRub, DateTime bakedAt, int shelfLifeDays, BreadQuality quality)
        : base(id, createdAt)
    {
        Name = name;
        Water = water;
        WeightGrams = weightGrams;
        PriceRub = priceRub;
        BakedAt = bakedAt;
        ShelfLifeDays = shelfLifeDays;
        Quality = quality;
        Validate();
    }

    /// <summary>Конструктор для создания новой сущности (id и время создаются автоматически).</summary>
    public Bread(string name, Water water, double weightGrams, decimal priceRub,
        DateTime bakedAt, int shelfLifeDays, BreadQuality quality)
        : this(Guid.NewGuid(), DateTime.UtcNow, name, water, weightGrams, priceRub,
            bakedAt, shelfLifeDays, quality)
    {
    }

    public string Name { get; }

    /// <summary>Свойство-сущность: вода, на которой замешан хлеб.</summary>
    public Water Water { get; }

    public double WeightGrams { get; }
    public decimal PriceRub { get; }
    public DateTime BakedAt { get; }
    public int ShelfLifeDays { get; }
    public BreadQuality Quality { get; }

    /// <summary>Дата истечения срока годности.</summary>
    [JsonIgnore]
    public DateTime ExpirationDate => BakedAt.AddDays(ShelfLifeDays);

    /// <summary>Цена за килограмм.</summary>
    [JsonIgnore]
    public decimal PricePerKg =>
        WeightGrams > 0 ? Math.Round(PriceRub / (decimal)(WeightGrams / 1000.0), 2) : 0m;

    // Удобные свойства для привязки колонок таблицы WinForms (DataGridView)
    [JsonIgnore] public string WaterName => Water.Name;
    [JsonIgnore] public string WaterSourceText => Water.Source.ToDisplayString();
    [JsonIgnore] public double WaterPh => Water.Ph;
    [JsonIgnore] public string WaterSuitability => Water.Suitability;
    [JsonIgnore] public string QualityText => Quality.ToDisplayString();

    public bool IsExpiredAt(DateTime moment) => moment > ExpirationDate;

    public bool IsFreshAt(DateTime moment) => !IsExpiredAt(moment);

    public TimeSpan RemainingShelfLifeAt(DateTime moment) => ExpirationDate - moment;

    public string StatusAt(DateTime moment) => IsExpiredAt(moment) ? "просрочен" : "свежий";

    /// <summary>Текущий статус свежести (для витрины).</summary>
    [JsonIgnore]
    public string StatusText => StatusAt(DateTime.UtcNow);

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new DomainException("У хлеба должно быть название.");
        if (Water is null)
            throw new DomainException("У хлеба должна быть указана вода (свойство-сущность).");
        if (!Water.IsSuitableForBread)
            throw new DomainException($"Вода «{Water.Name}» не подходит для хлебопечения: {Water.Suitability}.");
        if (WeightGrams is <= 0 or > 10_000)
            throw new DomainException("Масса хлеба должна лежать в диапазоне (0; 10 000] г.");
        if (PriceRub < 0)
            throw new DomainException("Цена хлеба не может быть отрицательной.");
        if (ShelfLifeDays is < 1 or > 30)
            throw new DomainException("Срок годности должен лежать в диапазоне 1–30 суток.");
    }

    /// <summary>Глубокое клонирование: клонируется и вложенная сущность-вода.</summary>
    public Bread Clone() =>
        new(Id, CreatedAt, Name, Water.Clone(), WeightGrams, PriceRub, BakedAt, ShelfLifeDays, Quality);

    public override string ToString() =>
        $"Хлеб «{Name}»: {WeightGrams:F0} г, {PriceRub:C}, вода «{Water.Name}» ({WaterSourceText}), {StatusText}, качество: {QualityText}";
}
