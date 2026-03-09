using System.Windows.Forms;

namespace ServiceCenter.Forms
{
    public class HelpForm : Form
    {
        public HelpForm()
        {
            TextBox box = new TextBox();

            box.Multiline = true;
            box.Dock = DockStyle.Fill;

            box.Text =
@"Система управление сервисным центром

Курсовой проект
2026

Студент: Никитенко Всеволод Александрович";

            Controls.Add(box);
        }
    }
}