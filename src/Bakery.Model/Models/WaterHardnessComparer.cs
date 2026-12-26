namespace Bakery.Model.Models;

/// <summary>Альтернативная сортировка воды — по жёсткости (реализация IComparer&lt;T&gt;).</summary>
public sealed class WaterHardnessComparer : IComparer<Water>
{
    public int Compare(Water? x, Water? y)
    {
        if (ReferenceEquals(x, y))
            return 0;
        if (x is null)
            return -1;
        if (y is null)
            return 1;
        return x.HardnessMgEqL.CompareTo(y.HardnessMgEqL);
    }
}
