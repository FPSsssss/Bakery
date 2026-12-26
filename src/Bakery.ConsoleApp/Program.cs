using System.Globalization;
using System.Text;
using Bakery.BusinessLogic;
using Bakery.Model.Common;
using Bakery.Model.Models;

namespace Bakery.ConsoleApp;

/// <summary>
/// Консольное представление (уровень Presentation, вариант 2 по заданию).
/// Все операции выполняются ТОЛЬКО через класс Logic — прямой работы с данными нет.
/// </summary>
internal static class Program
{
    private static Logic _logic = null!;

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "Пекарня «Золотая корочка» — консольное приложение";

        _logic = new Logic(Path.Combine(AppContext.BaseDirectory, "bakery.json"));
        _logic.BreadAdded += OnBreadAdded;
        _logic.BreadUpdated += OnBreadUpdated;
        _logic.BreadDeleted += OnBreadDeleted;
        _logic.SeedDemoData();

        PrintBanner();
        RunMainLoop();

        if (!Console.IsInputRedirected)
        {
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для завершения…");
            Console.ReadKey(true);
        }
    }

    private static void RunMainLoop()
    {
        while (true)
        {
            Console.WriteLine();
            PrintMenu();
            Console.Write("Ваш выбор: ");
            var choice = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1": ShowShelf(); break;
                    case "2": ShowWaters(); break;
                    case "3": AddBread(); break;
                    case "4": EditBread(); break;
                    case "5": DeleteBread(); break;
                    case "6": ShowGroupsByWater(); break;
                    case "7": ShowExpired(); break;
                    case "8": ShowBreadsByWater(); break;
                    case "9": ShowStatistics(); break;
                    case "10": AddWater(); break;
                    case "11": SaveToJson(); break;
                    case "12": LoadFromJson(); break;
                    case "0":
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        WriteError("Неизвестный пункт меню. Попробуйте ещё раз.");
                        break;
                }
            }
            catch (DomainException ex)
            {
                WriteError("Нарушено правило предметной области: " + ex.Message);
            }
            catch (Exception ex)
            {
                WriteError("Непредвиденная ошибка: " + ex.Message);
            }
        }
    }

    // ═══════════════ Пункты меню ═══════════════

    /// <summary>Чтение сущности: вся витрина.</summary>
    private static void ShowShelf()
    {
        Console.WriteLine($"Витрина ({_logic.Count} поз.):");
        if (_logic.Count == 0)
        {
            Console.WriteLine("  Витрина пуста.");
            return;
        }

        var index = 1;
        foreach (var bread in _logic.Breads)
            Console.WriteLine($"  {index++}. {bread}");
    }

    private static void ShowWaters()
    {
        Console.WriteLine("Каталог воды:");
        var index = 1;
        foreach (var water in _logic.Waters)
            Console.WriteLine($"  {index++}. {water}");
    }

    /// <summary>Создание сущности.</summary>
    private static void AddBread()
    {
        Console.WriteLine("Создание хлеба:");
        Console.Write("Название: ");
        var name = Console.ReadLine()?.Trim();
        var water = ChooseWater();
        var weight = ReadDouble("Масса, г (0; 10 000]: ");
        var price = ReadDecimal("Цена, руб (>= 0): ");
        var hoursAgo = ReadDouble("Выпечен сколько часов назад (0 = только что): ");
        var shelfLife = ReadInt("Срок годности, суток (1–30): ", 1, 30);
        var quality = ChooseQuality();

        var bread = _logic.CreateBread(name ?? string.Empty, water, weight, price,
            DateTime.UtcNow.AddHours(-hoursAgo), shelfLife, quality);
        Console.WriteLine("Создан: " + bread);
    }

    /// <summary>Изменение сущности.</summary>
    private static void EditBread()
    {
        if (_logic.Count == 0)
        {
            Console.WriteLine("Витрина пуста — изменять нечего.");
            return;
        }

        var index = ReadInt($"Номер хлеба (1–{_logic.Count}): ", 1, _logic.Count) - 1;
        var old = _logic.Breads[index];
        Console.WriteLine($"Изменяем: {old}");
        Console.Write("Новое название: ");
        var name = Console.ReadLine()?.Trim();
        var water = ChooseWater();
        var weight = ReadDouble("Новая масса, г (0; 10 000]: ");
        var price = ReadDecimal("Новая цена, руб (>= 0): ");
        var hoursAgo = ReadDouble("Выпечен сколько часов назад (0 = только что): ");
        var shelfLife = ReadInt("Срок годности, суток (1–30): ", 1, 30);
        var quality = ChooseQuality();

        var updated = _logic.UpdateBread(old.Id, name ?? string.Empty, water, weight, price,
            DateTime.UtcNow.AddHours(-hoursAgo), shelfLife, quality);
        Console.WriteLine("Изменён: " + updated);
    }

    /// <summary>Удаление сущности.</summary>
    private static void DeleteBread()
    {
        if (_logic.Count == 0)
        {
            Console.WriteLine("Витрина пуста — удалять нечего.");
            return;
        }

        var index = ReadInt($"Номер хлеба (1–{_logic.Count}): ", 1, _logic.Count) - 1;
        var bread = _logic.Breads[index];
        Console.Write($"Удалить «{bread.Name}»? (д/н): ");
        var answer = Console.ReadLine()?.Trim().ToLowerInvariant();
        if (answer is "д" or "да" or "y" or "yes")
        {
            _logic.DeleteBread(bread.Id);
            Console.WriteLine("Удалён.");
        }
        else
        {
            Console.WriteLine("Удаление отменено.");
        }
    }

    /// <summary>Бизнес-функция 1: группировка хлеба по источнику воды.</summary>
    private static void ShowGroupsByWater()
    {
        Console.WriteLine("Группировка хлеба по источнику воды (бизнес-функция 1):");
        foreach (var group in _logic.GroupBreadsByWaterSource())
        {
            Console.WriteLine($"  {group.Key.ToDisplayString()} — {group.Value.Count} шт.");
            foreach (var bread in group.Value)
                Console.WriteLine($"      • {bread.Name} ({bread.WeightGrams:F0} г, {bread.PriceRub:C})");
        }
    }

    /// <summary>Бизнес-функция 2: просроченный хлеб.</summary>
    private static void ShowExpired()
    {
        Console.WriteLine("Просроченный хлеб (бизнес-функция 2):");
        var expired = _logic.GetExpiredBreads(DateTime.UtcNow);
        if (expired.Count == 0)
        {
            Console.WriteLine("  Просроченного хлеба нет — всё свежее!");
            return;
        }

        foreach (var bread in expired)
            Console.WriteLine($"  • {bread.Name} — срок истёк {bread.ExpirationDate:g} " +
                              $"({(DateTime.UtcNow - bread.ExpirationDate).TotalDays:F1} сут. назад)");
    }

    /// <summary>Бизнес-функция 3: хлеб на конкретной воде.</summary>
    private static void ShowBreadsByWater()
    {
        Console.WriteLine("Хлеб на конкретной воде (бизнес-функция 3):");
        var water = ChooseWater();
        var found = _logic.GetBreadsByWater(water.Name);
        if (found.Count == 0)
        {
            Console.WriteLine($"  На воде «{water.Name}» хлеба нет.");
            return;
        }

        foreach (var bread in found)
            Console.WriteLine($"  • {bread}");
    }

    private static void ShowStatistics()
    {
        var now = DateTime.UtcNow;
        Console.WriteLine("Статистика витрины:");
        Console.WriteLine($"  Позиций: {_logic.Count}");
        Console.WriteLine($"  Свежих: {_logic.CountFresh(now)}");
        Console.WriteLine($"  Просрочено: {_logic.CountExpired(now)}");
        Console.WriteLine($"  Средняя цена: {_logic.AveragePrice():C}");
        Console.WriteLine($"  Стоимость витрины: {_logic.TotalCost():C}");
        var most = _logic.MostExpensive();
        if (most is not null)
            Console.WriteLine($"  Самый дорогой: «{most.Name}» — {most.PriceRub:C}");
    }

    private static void AddWater()
    {
        Console.WriteLine("Добавление воды в каталог (значения проверяются правилами предметной области):");
        Console.Write("Название: ");
        var name = Console.ReadLine()?.Trim();
        Console.WriteLine("Источник: 1 — родниковая, 2 — артезианская, 3 — водопроводная, 4 — фильтрованная");
        var source = ReadInt("Источник: ", 1, 4) switch
        {
            1 => WaterSource.Spring,
            2 => WaterSource.Artesian,
            3 => WaterSource.Tap,
            _ => WaterSource.Filtered
        };
        var ph = ReadDouble("pH (0–14): ");
        var hardness = ReadDouble("Жёсткость, мг-экв/л (>= 0): ");
        var temperature = ReadDouble("Температура, °C: ");
        var price = ReadDecimal("Цена за литр, руб: ");
        Console.Write("Производитель: ");
        var manufacturer = Console.ReadLine()?.Trim();

        var water = _logic.CreateWater(name ?? string.Empty, source, ph, hardness, temperature,
            price, manufacturer ?? string.Empty);
        Console.WriteLine("Добавлена: " + water);
    }

    private static void SaveToJson()
    {
        _logic.SaveToJson();
        Console.WriteLine($"Витрина сохранена в файл: {_logic.StorageFilePath}");
    }

    private static void LoadFromJson()
    {
        _logic.LoadFromJson();
        Console.WriteLine("Витрина загружена из JSON.");
    }

    // ═══════════════ Вспомогательные методы ═══════════════

    private static Water ChooseWater()
    {
        Console.WriteLine("Вода:");
        for (var i = 0; i < _logic.Waters.Count; i++)
            Console.WriteLine($"  {i + 1}. {_logic.Waters[i]}");
        var index = ReadInt($"Номер воды (1–{_logic.Waters.Count}): ", 1, _logic.Waters.Count) - 1;
        return _logic.Waters[index];
    }

    private static BreadQuality ChooseQuality()
    {
        Console.WriteLine("Качество: 0 — не оценено, 1 — отличное, 2 — хорошее, 3 — удовлетворительное, 4 — брак");
        return ReadInt("Качество: ", 0, 4) switch
        {
            1 => BreadQuality.Excellent,
            2 => BreadQuality.Good,
            3 => BreadQuality.Satisfactory,
            4 => BreadQuality.Defective,
            _ => BreadQuality.NotEvaluated
        };
    }

    private static void OnBreadAdded(object? sender, BreadChangedEventArgs e) =>
        Console.WriteLine($"[СОБЫТИЕ] На витрину добавлен хлеб «{e.Bread.Name}»");

    private static void OnBreadUpdated(object? sender, BreadChangedEventArgs e) =>
        Console.WriteLine($"[СОБЫТИЕ] Изменён хлеб «{e.Bread.Name}»");

    private static void OnBreadDeleted(object? sender, BreadChangedEventArgs e) =>
        Console.WriteLine($"[СОБЫТИЕ] С витрины удалён хлеб «{e.Bread.Name}»");

    private static void PrintBanner()
    {
        Console.WriteLine("================================================================");
        Console.WriteLine("  ПЕКАРНЯ «ЗОЛОТАЯ КОРОЧКА» — консольное приложение");
        Console.WriteLine("  Трёхслойная архитектура: Представление -> Logic -> Модель");
        Console.WriteLine("================================================================");
    }

    private static void PrintMenu()
    {
        Console.WriteLine("Меню:");
        Console.WriteLine("   1. Показать витрину (чтение)");
        Console.WriteLine("   2. Показать каталог воды");
        Console.WriteLine("   3. Добавить хлеб (создание)");
        Console.WriteLine("   4. Изменить хлеб (изменение)");
        Console.WriteLine("   5. Удалить хлеб (удаление)");
        Console.WriteLine("   6. Группировка хлеба по источнику воды (бизнес-функция 1)");
        Console.WriteLine("   7. Просроченный хлеб (бизнес-функция 2)");
        Console.WriteLine("   8. Хлеб на конкретной воде (бизнес-функция 3)");
        Console.WriteLine("   9. Статистика витрины");
        Console.WriteLine("  10. Добавить воду в каталог");
        Console.WriteLine("  11. Сохранить витрину в JSON");
        Console.WriteLine("  12. Загрузить витрину из JSON");
        Console.WriteLine("   0. Выход");
    }

    private static void WriteError(string message)
    {
        var previous = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ForegroundColor = previous;
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out var value) && value >= min && value <= max)
                return value;
            Console.WriteLine($"   Введите целое число от {min} до {max}.");
        }
    }

    private static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (double.TryParse(input, NumberStyles.Float, CultureInfo.CurrentCulture, out var value)
                || double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                return value;
            Console.WriteLine("   Введите корректное число (например, 7,2 или 7.2).");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine();
            if (decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out var value)
                || decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
                return value;
            Console.WriteLine("   Введите корректное число (например, 59,90 или 59.90).");
        }
    }
}
