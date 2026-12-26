using Bakery.Model.Common;
using Bakery.Model.Models;

namespace Bakery.Tests;

/// <summary>
/// Тесты сущности «Хлеб».
/// Главное: проверка ТРЕБОВАНИЯ «в одной из сущностей должно быть свойство другой сущности»
/// — Bread.Water является свойством типа другой сущности (Water).
/// </summary>
public class BreadTests
{
    [Fact]
    public void Water_Property_IsPropertyOfAnotherEntity()
    {
        var water = TestData.Water();
        var bread = new Bread("Хлеб", water, 700, 120m, DateTime.UtcNow, 3, BreadQuality.Good);

        Assert.Same(water, bread.Water);
        Assert.IsType<Water>(bread.Water);
        Assert.Equal(water.Name, bread.WaterName);
        Assert.Equal(water.Ph, bread.WaterPh);
    }

    [Fact]
    public void Constructor_Throws_WhenWaterIsNull() =>
        Assert.Throws<DomainException>(() =>
            new Bread("Хлеб", null!, 700, 120m, DateTime.UtcNow, 3, BreadQuality.Good));

    [Fact]
    public void Constructor_Throws_WhenWaterIsUnsuitable()
    {
        var hardWater = new Water("Жёсткая", WaterSource.Tap, 8.5, 12.0, 10.0, 1m, "Завод");
        Assert.Throws<DomainException>(() =>
            new Bread("Хлеб", hardWater, 700, 120m, DateTime.UtcNow, 3, BreadQuality.Good));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    [InlineData(20_000)]
    public void Constructor_Throws_WhenWeightIsOutOfRange(double weight) =>
        Assert.Throws<DomainException>(() =>
            new Bread("Хлеб", TestData.Water(), weight, 120m, DateTime.UtcNow, 3, BreadQuality.Good));

    [Fact]
    public void Constructor_Throws_WhenPriceIsNegative() =>
        Assert.Throws<DomainException>(() =>
            new Bread("Хлеб", TestData.Water(), 700, -5m, DateTime.UtcNow, 3, BreadQuality.Good));

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    public void Constructor_Throws_WhenShelfLifeIsOutOfRange(int shelfLife) =>
        Assert.Throws<DomainException>(() =>
            new Bread("Хлеб", TestData.Water(), 700, 120m, DateTime.UtcNow, shelfLife, BreadQuality.Good));

    [Fact]
    public void ExpirationDate_IsBakedAtPlusShelfLife()
    {
        var bakedAt = DateTime.UtcNow.AddDays(-1);
        var bread = new Bread("Хлеб", TestData.Water(), 700, 120m, bakedAt, 3, BreadQuality.Good);

        Assert.Equal(bakedAt.AddDays(3), bread.ExpirationDate);
    }

    [Fact]
    public void IsExpiredAt_ReturnsTrue_AfterShelfLife()
    {
        var bakedAt = DateTime.UtcNow.AddDays(-4);
        var bread = new Bread("Хлеб", TestData.Water(), 700, 120m, bakedAt, 3, BreadQuality.Good);

        Assert.True(bread.IsExpiredAt(DateTime.UtcNow));
        Assert.False(bread.IsFreshAt(DateTime.UtcNow));
    }

    [Fact]
    public void PricePerKg_IsCalculatedFromPriceAndWeight()
    {
        var bread = new Bread("Хлеб", TestData.Water(), 700, 120m, DateTime.UtcNow, 3, BreadQuality.Good);

        Assert.Equal(171.43m, bread.PricePerKg);
    }

    [Fact]
    public void Clone_ProducesDeepCopy()
    {
        var bread = TestData.Bread();
        var clone = bread.Clone();

        Assert.NotSame(bread, clone);
        Assert.NotSame(bread.Water, clone.Water);
        Assert.Equal(bread.Id, clone.Id);
        Assert.Equal(bread.Name, clone.Name);
        Assert.True(bread.Water == clone.Water);
    }

    [Fact]
    public void StatusAt_ReflectsFreshness()
    {
        var fresh = TestData.Bread();
        var stale = new Bread("Черствый", TestData.Water(), 700, 120m,
            DateTime.UtcNow.AddDays(-10), 3, BreadQuality.Good);

        Assert.Equal("свежий", fresh.StatusAt(DateTime.UtcNow));
        Assert.Equal("просрочен", stale.StatusAt(DateTime.UtcNow));
    }
}
