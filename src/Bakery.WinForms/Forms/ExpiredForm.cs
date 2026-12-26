using Bakery.BusinessLogic;

namespace Bakery.WinForms;

/// <summary>Окно отчёта: просроченный хлеб (бизнес-функция 2).</summary>
public sealed class ExpiredForm : Form
{
    public ExpiredForm(Logic logic)
    {
        Text = "Просроченный хлеб";
        Width = 620;
        Height = 370;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;

        var list = new ListBox { Dock = DockStyle.Fill, HorizontalScrollbar = true, Font = new Font("Consolas", 10) };
        var expired = logic.GetExpiredBreads(DateTime.UtcNow);
        if (expired.Count == 0)
        {
            list.Items.Add("Просроченного хлеба нет — всё свежее!");
        }
        else
        {
            foreach (var bread in expired)
                list.Items.Add($"{bread.Name} — срок истёк {bread.ExpirationDate:g} " +
                               $"({(DateTime.UtcNow - bread.ExpirationDate).TotalDays:F1} сут. назад)");
        }

        Controls.Add(list);
    }
}
