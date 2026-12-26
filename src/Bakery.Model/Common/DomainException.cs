namespace Bakery.Model.Common;

/// <summary>
/// Исключение предметной области: сигнализирует о нарушении бизнес-правила.
/// Именно его ловят оба представления (WinForms и консоль), чтобы показать
/// пользователю понятное сообщение.
/// </summary>
public sealed class DomainException : Exception
{
    public DomainException(string message)
        : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
