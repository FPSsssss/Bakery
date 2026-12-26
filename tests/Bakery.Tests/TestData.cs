using Bakery.Model.Models;

namespace Bakery.Tests;

/// <summary>Фабрика тестовых данных.</summary>
internal static class TestData
{
    public static Water Water(double ph = 7.0, double hardness = 4.0) =>
        new("Вода тестовая", WaterSource.Spring, ph, hardness, 10.0, 4.50m, "Тест-завод");

    public static Bread Bread() =>
        new("Хлеб тестовый", Water(), 700, 120.00m, DateTime.UtcNow, 3, BreadQuality.Good);
}
