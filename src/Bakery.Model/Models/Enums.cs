namespace Bakery.Model.Models;

/// <summary>Источник воды.</summary>
public enum WaterSource
{
    NotSpecified,
    Spring,
    Artesian,
    Tap,
    Filtered
}

/// <summary>Оценка качества хлеба.</summary>
public enum BreadQuality
{
    NotEvaluated,
    Excellent,
    Good,
    Satisfactory,
    Defective
}

/// <summary>Методы расширения для «человекочитаемого» вывода перечислений.</summary>
public static class EnumExtensions
{
    public static string ToDisplayString(this WaterSource source) => source switch
    {
        WaterSource.Spring => "родниковая",
        WaterSource.Artesian => "артезианская",
        WaterSource.Tap => "водопроводная",
        WaterSource.Filtered => "фильтрованная",
        _ => "не указан"
    };

    public static string ToDisplayString(this BreadQuality quality) => quality switch
    {
        BreadQuality.Excellent => "отличное",
        BreadQuality.Good => "хорошее",
        BreadQuality.Satisfactory => "удовлетворительное",
        BreadQuality.Defective => "брак",
        _ => "не оценено"
    };
}
