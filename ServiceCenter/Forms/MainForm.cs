using System.Windows.Forms;
using ServiceCenter.Models;

namespace ServiceCenter.Forms
{
    public class MainForm : Form
    {
        public MainForm()
        {
            Text = "Service Center";

            MenuStrip menu = new MenuStrip();

            var orders = new ToolStripMenuItem("Orders");
            var pending = new ToolStripMenuItem("Pending");
            var income = new ToolStripMenuItem("Income");
            var help = new ToolStripMenuItem("Help");

            orders.Click += (s, e) => new OrdersForm().ShowDialog();
            pending.Click += (s, e) => new PendingForm().ShowDialog();
            income.Click += (s, e) => new IncomeForm().ShowDialog();
            help.Click += (s, e) => new HelpForm().ShowDialog();

            menu.Items.AddRange(new ToolStripItem[]
            {
                orders,pending,income,help
            });

            MainMenuStrip = menu;
            Controls.Add(menu);
        }
    }
}