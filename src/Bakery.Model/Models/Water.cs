using System.Text.Json.Serialization;
using Bakery.Model.Common;

namespace Bakery.Model.Models;

/// <summary>
/// Сущность «Вода» — вода, на которой замешивается хлеб.
/// Демонстрирует: наследование (Entity), интерфейсы ICloneable, IComparable, IValidatable,
/// инкапсуляцию, валидацию, переопределение ToString/Equals/GetHashCode и операторов сравнения.
/// </summary>
public sealed class Water : Entity, ICloneable<Water>, IComparable<Water>, IValidatable
{
    private const double AbsoluteZeroC = -273.15;
    private const double MinPh = 0.0;
    private const double MaxPh = 14.0;
    private const double MinBreadPh = 6.0;
    private const double MaxBreadPh = 8.0;
    private const double MaxBreadHardnessMgEqL = 7.0;

    /// <summary>Полный конструктор: используется при создании, клонировании и десериализации из JSON.</summary>
    [JsonConstructor]
    public Water(Guid id, DateTime createdAt, string name, WaterSource source, double ph,
        double hardnessMgEqL, double temperatureC, decimal pricePerLiter, string manufacturer)
        : base(id, createdAt)
    {
        Name = name;
        Source = source;
        Ph = ph;
        HardnessMgEqL = hardnessMgEqL;
        TemperatureC = temperatureC;
        PricePerLiter = pricePerLiter;
        Manufacturer = manufacturer;
        Validate();
    }

    /// <summary>Конструктор для создания новой сущности (id и время создаются автоматически).</summary>
    public Water(string name, WaterSource source, double ph, double hardnessMgEqL,
        double temperatureC, decimal pricePerLiter, string manufacturer)
        : this(Guid.NewGuid(), DateTime.UtcNow, name, source, ph, hardnessMgEqL,
            temperatureC, pricePerLiter, manufacturer)
    {
    }

    public string Name { get; }
    public WaterSource Source { get; }
    public double Ph { get; }
    public double HardnessMgEqL { get; }
    public double TemperatureC { get; }
    public decimal PricePerLiter { get; }
    public string Manufacturer { get; }

    /// <summary>Подходит ли вода для хлебопечения без водоподготовки.</summary>
    [JsonIgnore]
    public bool IsSuitableForBread =>
        Ph is >= MinBreadPh and <= MaxBreadPh && HardnessMgEqL <= MaxBreadHardnessMgEqL;

    /// <summary>Текстовый вывод о пригодности воды.</summary>
    [JsonIgnore]
    public string Suitability => IsSuitableForBread ? "подходит для хлебопечения" : "нужна водоподготовка";

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
            throw new DomainException("Название воды не может быть пустым.");
        if (Ph is < MinPh or > MaxPh)
            throw new DomainException($"pH воды должен лежать в диапазоне [{MinPh:F1}; {MaxPh:F1}], а задан {Ph:F1}.");
        if (HardnessMgEqL < 0)
            throw new DomainException("Жёсткость воды не может быть отрицательной.");
        if (TemperatureC < AbsoluteZeroC)
            throw new DomainException($"Температура воды не может быть ниже {AbsoluteZeroC:F1} °C (абсолютный ноль).");
        if (PricePerLiter < 0)
            throw new DomainException("Цена за литр не может быть отрицательной.");
        if (string.IsNullOrWhiteSpace(Manufacturer))
            throw new DomainException("Производитель воды не указан.");
    }

    /// <summary>Копия сущности с тем же идентификатором.</summary>
    public Water Clone() =>
        new(Id, CreatedAt, Name, Source, Ph, HardnessMgEqL, TemperatureC, PricePerLiter, Manufacturer);

    /// <summary>Сравнение для сортировки: сначала по pH, затем по жёсткости.</summary>
    public int CompareTo(Water? other)
    {
        if (other is null)
            return 1;
        var byPh = Ph.CompareTo(other.Ph);
        return byPh != 0 ? byPh : HardnessMgEqL.CompareTo(other.HardnessMgEqL);
    }

    /// <summary>Сравнение по значению (все характеристики, кроме служебных полей).</summary>
    public bool Equals(Water? other) =>
        other is not null
        && Name == other.Name
        && Source == other.Source
        && Ph.Equals(other.Ph)
        && HardnessMgEqL.Equals(other.HardnessMgEqL)
        && TemperatureC.Equals(other.TemperatureC)
        && PricePerLiter == other.PricePerLiter
        && Manufacturer == other.Manufacturer;

    public override bool Equals(object? obj) => Equals(obj as Water);

    public override int GetHashCode() =>
        HashCode.Combine(Name, Source, Ph, HardnessMgEqL, TemperatureC, PricePerLiter, Manufacturer);

    public static bool operator ==(Water? left, Water? right) => Equals(left, right);

    public static bool operator !=(Water? left, Water? right) => !Equals(left, right);

    public override string ToString() =>
        $"Вода «{Name}»: {Source.ToDisplayString()}, pH = {Ph:F1}, жёсткость = {HardnessMgEqL:F2} мг-экв/л, {PricePerLiter:C}/л — {Suitability}";
}
