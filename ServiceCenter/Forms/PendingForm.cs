using System.Windows.Forms;
using ServiceCenter.Services;

namespace ServiceCenter.Forms
{
    public class PendingForm : Form
    {
        public PendingForm()
        {
            DataGridView grid = new DataGridView();
            grid.Dock = DockStyle.Fill;

            Controls.Add(grid);

            grid.DataSource = OrderService.GetPending();
        }
    }
}