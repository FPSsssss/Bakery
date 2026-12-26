namespace Bakery.Model.Common;

/// <summary>Сущности, умеющие проверять собственную корректность.</summary>
public interface IValidatable
{
    /// <summary>
    /// Проверяет корректность состояния сущности.
    /// При нарушении правил выбрасывает <see cref="DomainException"/>.
    /// </summary>
    void Validate();
}
