using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ServiceCenter.Models;
using ServiceCenter.Services;

namespace ServiceCenter.Forms
{
    public class OrdersForm : Form
    {
        DataGridView grid = new DataGridView();

        public OrdersForm()
        {
            Text = "Orders";

            grid.Dock = DockStyle.Fill;

            Controls.Add(grid);

            LoadData();
        }

        void LoadData()
        {
            grid.DataSource = OrderService.GetOrders();
        }
    }
}