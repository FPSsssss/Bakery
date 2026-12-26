using System.Text;
using Bakery.BusinessLogic;

namespace Bakery.WinForms;

/// <summary>Окно отчёта: статистика витрины.</summary>
public sealed class StatisticsForm : Form
{
    public StatisticsForm(Logic logic)
    {
        Text = "Статистика витрины";
        Width = 540;
        Height = 380;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;

        var now = DateTime.UtcNow;
        var text = new StringBuilder();
        text.AppendLine($"Позиций на витрине: {logic.Count}");
        text.AppendLine($"Свежих: {logic.CountFresh(now)}");
        text.AppendLine($"Просрочено: {logic.CountExpired(now)}");
        text.AppendLine($"Средняя цена: {logic.AveragePrice():C}");
        text.AppendLine($"Стоимость витрины: {logic.TotalCost():C}");
        var most = logic.MostExpensive();
        if (most is not null)
            text.AppendLine($"Самый дорогой: «{most.Name}» — {most.PriceRub:C}");
        text.AppendLine();
        text.AppendLine("По убыванию цены:");
        foreach (var bread in logic.SortedByPriceDescending())
            text.AppendLine($"  • {bread.Name} — {bread.PriceRub:C}");

        var box = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Text = text.ToString(),
            Font = new Font("Consolas", 10)
        };
        Controls.Add(box);
    }
}
