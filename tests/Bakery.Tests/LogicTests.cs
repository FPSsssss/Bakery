using Bakery.BusinessLogic;
using Bakery.Model.Common;
using Bakery.Model.Models;

namespace Bakery.Tests;

/// <summary>
/// Тесты класса Logic: CRUD-функции, бизнес-функции, статистика, JSON-хранилище.
/// </summary>
public class LogicTests
{
    private static Logic CreateLogic()
    {
        var path = Path.Combine(Path.GetTempPath(), $"bakery-logic-test-{Guid.NewGuid():N}.json");
        return new Logic(path);
    }

    [Fact]
    public void CreateBread_AddsToShelf_AndRaisesEvent()
    {
        var logic = CreateLogic();
        Bread? captured = null;
        logic.BreadAdded += (_, e) => captured = e.Bread;

        var bread = logic.CreateBread("Батон", logic.Waters[0], 400, 50m,
            DateTime.UtcNow, 3, BreadQuality.Good);

        Assert.Equal(1, logic.Count);
        Assert.Same(bread, captured);
        Assert.Same(bread, logic.ReadBread(bread.Id));
        Assert.Same(bread, logic.ReadBread("батон"));
    }

    [Fact]
    public void CreateBread_Throws_OnDuplicateName()
    {
        var logic = CreateLogic();
        logic.CreateBread("Батон", logic.Waters[0], 400, 50m, DateTime.UtcNow, 3, BreadQuality.Good);

        Assert.Throws<DomainException>(() =>
            logic.CreateBread("БАТОН", logic.Waters[0], 400, 50m, DateTime.UtcNow, 3, BreadQuality.Good));
    }

    [Fact]
    public void UpdateBread_ReplacesEntity_BySameId()
    {
        var logic = CreateLogic();
        var bread = logic.CreateBread("Батон", logic.Waters[0], 400, 50m,
            DateTime.UtcNow, 3, BreadQuality.Good);

        var updated = logic.UpdateBread(bread.Id, "Батон новый", logic.Waters[1],
            500, 70m, DateTime.UtcNow, 4, BreadQuality.Excellent);

        Assert.NotNull(updated);
        Assert.Equal(1, logic.Count);
        Assert.Equal(bread.Id, updated!.Id);
        Assert.Equal("Батон новый", logic.ReadBread(bread.Id)!.Name);
        Assert.Equal(500, logic.ReadBread(bread.Id)!.WeightGrams);
    }

    [Fact]
    public void DeleteBread_RemovesEntity_AndRaisesEvent()
    {
        var logic = CreateLogic();
        var bread = logic.CreateBread("Батон", logic.Waters[0], 400, 50m,
            DateTime.UtcNow, 3, BreadQuality.Good);
        Bread? captured = null;
        logic.BreadDeleted += (_, e) => captured = e.Bread;

        var result = logic.DeleteBread(bread.Id);

        Assert.True(result);
        Assert.Equal(0, logic.Count);
        Assert.Same(bread, captured);
        Assert.Null(logic.ReadBread(bread.Id));
    }

    [Fact]
    public void GroupBreadsByWaterSource_GroupsCorrectly()
    {
        var logic = CreateLogic();
        logic.CreateBread("На родниковой", logic.Waters[0], 400, 50m, DateTime.UtcNow, 3, BreadQuality.Good);
        logic.CreateBread("На артезианской", logic.Waters[1], 450, 60m, DateTime.UtcNow, 3, BreadQuality.Good);

        var groups = logic.GroupBreadsByWaterSource();

        Assert.Single(groups[WaterSource.Spring]);
        Assert.Single(groups[WaterSource.Artesian]);
        Assert.Empty(groups[WaterSource.Filtered]);
        Assert.Equal("На родниковой", groups[WaterSource.Spring][0].Name);
    }

    [Fact]
    public void GetExpiredBreads_ReturnsOnlyExpired()
    {
        var logic = CreateLogic();
        logic.CreateBread("Свежий", logic.Waters[0], 400, 50m, DateTime.UtcNow, 3, BreadQuality.Good);
        logic.CreateBread("Черствый", logic.Waters[0], 400, 50m, DateTime.UtcNow.AddDays(-10), 3, BreadQuality.Good);

        var expired = logic.GetExpiredBreads(DateTime.UtcNow);

        Assert.Single(expired);
        Assert.Equal("Черствый", expired[0].Name);
    }

    [Fact]
    public void GetBreadsByWater_FiltersByWaterName()
    {
        var logic = CreateLogic();
        logic.CreateBread("На родниковой", logic.Waters[0], 400, 50m, DateTime.UtcNow, 3, BreadQuality.Good);
        logic.CreateBread("На артезианской", logic.Waters[1], 450, 60m, DateTime.UtcNow, 3, BreadQuality.Good);

        var found = logic.GetBreadsByWater(logic.Waters[0].Name);

        Assert.Single(found);
        Assert.Equal("На родниковой", found[0].Name);
    }

    [Fact]
    public void Statistics_ComputeCorrectly()
    {
        var logic = CreateLogic();
        logic.CreateBread("Дешёвый", logic.Waters[0], 400, 50m, DateTime.UtcNow, 3, BreadQuality.Good);
        logic.CreateBread("Дорогой", logic.Waters[0], 400, 150m, DateTime.UtcNow, 3, BreadQuality.Good);

        Assert.Equal(100m, logic.AveragePrice());
        Assert.Equal(200m, logic.TotalCost());
        Assert.Equal("Дорогой", logic.MostExpensive()!.Name);
    }

    [Fact]
    public void SaveAndLoadJson_RoundTripsEntities()
    {
        var path = Path.Combine(Path.GetTempPath(), $"bakery-json-test-{Guid.NewGuid():N}.json");
        try
        {
            var logic = new Logic(path);
            var bread = logic.CreateBread("Батон", logic.Waters[0], 400, 59.90m,
                DateTime.UtcNow.AddHours(-1), 3, BreadQuality.Good);
            logic.SaveToJson();

            var loaded = new Logic(path);
            loaded.LoadFromJson();
            var restored = Assert.Single(loaded.Breads);

            Assert.Equal(bread.Id, restored.Id);
            Assert.Equal(bread.Name, restored.Name);
            Assert.Equal(bread.PriceRub, restored.PriceRub);
            Assert.Equal(bread.Water.Name, restored.Water.Name);
            Assert.Equal(bread.Water.Ph, restored.Water.Ph);
            Assert.Equal(bread.Quality, restored.Quality);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void CreateWater_Throws_OnDuplicateName()
    {
        var logic = CreateLogic();

        Assert.Throws<DomainException>(() =>
            logic.CreateWater(logic.Waters[0].Name, WaterSource.Spring, 7.0, 4.0, 10.0, 1m, "Завод"));
    }
}
