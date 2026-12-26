namespace Bakery.WinForms;

/// <summary>Окно «О программе».</summary>
public sealed class AboutForm : Form
{
    public AboutForm()
    {
        Text = "О программе";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 270);

        var label = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 10),
            Text = "Пекарня «Золотая корочка»\n" +
                   "Практическая работа по программированию (2 курс)\n\n" +
                   "Трёхслойная архитектура:\n" +
                   "Представление (WinForms + Консоль) → класс Logic → Модель\n\n" +
                   "Сущность «Хлеб» содержит свойство другой сущности — «Вода» (Bread.Water).\n" +
                   "Слой модели изолирован от представлений."
        };
        var okButton = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            Dock = DockStyle.Bottom,
            Height = 40
        };

        Controls.Add(label);
        Controls.Add(okButton);
        AcceptButton = okButton;
    }
}
