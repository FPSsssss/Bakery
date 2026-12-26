namespace Bakery.Model.Common;

/// <summary>Глубокое клонирование сущности.</summary>
/// <typeparam name="T">Тип клонируемой сущности.</typeparam>
public interface ICloneable<out T>
{
    /// <summary>Создаёт независимую копию сущности (включая вложенные сущности).</summary>
    T Clone();
}
