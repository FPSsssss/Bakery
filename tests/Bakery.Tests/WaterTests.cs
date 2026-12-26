using Bakery.Model.Common;
using Bakery.Model.Models;

namespace Bakery.Tests;

/// <summary>Тесты сущности «Вода»: валидация, сравнение, клонирование, сортировка.</summary>
public class WaterTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesWater()
    {
        var water = new Water("Родниковая", WaterSource.Spring, 7.0, 4.0, 10.0, 4.5m, "Завод");

        Assert.Equal("Родниковая", water.Name);
        Assert.Equal(WaterSource.Spring, water.Source);
        Assert.Equal(7.0, water.Ph);
        Assert.NotEqual(Guid.Empty, water.Id);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(14.1)]
    public void Constructor_Throws_WhenPhOutOfRange(double ph) =>
        Assert.Throws<DomainException>(() =>
            new Water("Вода", WaterSource.Spring, ph, 4.0, 10.0, 4.5m, "Завод"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_Throws_WhenNameIsBlank(string name) =>
        Assert.Throws<DomainException>(() =>
            new Water(name, WaterSource.Spring, 7.0, 4.0, 10.0, 4.5m, "Завод"));

    [Fact]
    public void Constructor_Throws_WhenHardnessIsNegative() =>
        Assert.Throws<DomainException>(() =>
            new Water("Вода", WaterSource.Spring, 7.0, -1.0, 10.0, 4.5m, "Завод"));

    [Fact]
    public void Constructor_Throws_WhenTemperatureBelowAbsoluteZero() =>
        Assert.Throws<DomainException>(() =>
            new Water("Вода", WaterSource.Spring, 7.0, 4.0, -300.0, 4.5m, "Завод"));

    [Fact]
    public void Constructor_Throws_WhenPriceIsNegative() =>
        Assert.Throws<DomainException>(() =>
            new Water("Вода", WaterSource.Spring, 7.0, 4.0, 10.0, -1m, "Завод"));

    [Fact]
    public void IsSuitableForBread_ReturnsFalse_ForHardWater()
    {
        var water = new Water("Жёсткая", WaterSource.Tap, 7.0, 12.0, 10.0, 1m, "Завод");
        Assert.False(water.IsSuitableForBread);
    }

    [Fact]
    public void IsSuitableForBread_ReturnsTrue_ForSoftNeutralWater()
    {
        var water = new Water("Мягкая", WaterSource.Spring, 7.2, 3.0, 10.0, 1m, "Завод");
        Assert.True(water.IsSuitableForBread);
    }

    [Fact]
    public void Equals_ReturnsTrue_ForSamePropertyValues()
    {
        var a = new Water("Одинаковая", WaterSource.Spring, 7.0, 4.0, 10.0, 4.5m, "Завод");
        var b = new Water("Одинаковая", WaterSource.Spring, 7.0, 4.0, 10.0, 4.5m, "Завод");

        Assert.NotSame(a, b);
        Assert.True(a == b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void Clone_ProducesIndependentCopy_WithSameValues()
    {
        var original = new Water("Вода", WaterSource.Spring, 7.0, 4.0, 10.0, 4.5m, "Завод");
        var clone = original.Clone();

        Assert.NotSame(original, clone);
        Assert.True(original == clone);
        Assert.Equal(original.Id, clone.Id);
    }

    [Fact]
    public void CompareTo_SortsByPh()
    {
        var waters = new List<Water>
        {
            new("Высокий pH", WaterSource.Spring, 7.5, 1.0, 10.0, 1m, "З"),
            new("Низкий pH", WaterSource.Spring, 6.5, 1.0, 10.0, 1m, "З")
        };
        waters.Sort();

        Assert.Equal(6.5, waters[0].Ph);
        Assert.Equal(7.5, waters[1].Ph);
    }

    [Fact]
    public void WaterHardnessComparer_SortsByHardness()
    {
        var waters = new List<Water>
        {
            new("Жёсткая", WaterSource.Tap, 7.0, 12.0, 10.0, 1m, "З"),
            new("Мягкая", WaterSource.Spring, 7.0, 2.0, 10.0, 1m, "З")
        };
        waters.Sort(new WaterHardnessComparer());

        Assert.Equal(2.0, waters[0].HardnessMgEqL);
        Assert.Equal(12.0, waters[1].HardnessMgEqL);
    }
}
