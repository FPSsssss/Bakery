using Bakery.BusinessLogic;
using Bakery.Model.Models;

namespace Bakery.WinForms;

/// <summary>Окно отчёта: группировка хлеба по источнику воды (бизнес-функция 1).</summary>
public sealed class GroupForm : Form
{
    public GroupForm(Logic logic)
    {
        Text = "Группировка хлеба по источнику воды";
        Width = 620;
        Height = 470;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;

        var tree = new TreeView { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10) };
        foreach (var group in logic.GroupBreadsByWaterSource())
        {
            var node = tree.Nodes.Add($"{group.Key.ToDisplayString()} — {group.Value.Count} шт.");
            foreach (var bread in group.Value)
                node.Nodes.Add($"{bread.Name} — {bread.WeightGrams:F0} г, {bread.PriceRub:C}");
            node.Expand();
        }

        Controls.Add(tree);
    }
}
