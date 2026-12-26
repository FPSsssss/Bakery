namespace Bakery.Model.Models;

/// <summary>Аргументы событий изменения коллекции хлеба (для слоя представления).</summary>
public sealed class BreadChangedEventArgs : EventArgs
{
    public BreadChangedEventArgs(Bread bread) => Bread = bread;

    public Bread Bread { get; }
}
