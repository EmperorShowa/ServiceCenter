using System;
using System.Windows.Forms;
using ServiceCenter.Services;

namespace ServiceCenter.Forms
{
    public class IncomeForm : Form
    {
        DateTimePicker start = new DateTimePicker();
        DateTimePicker end = new DateTimePicker();
        Label result = new Label();

        public IncomeForm()
        {
            start.Top = 20;
            end.Top = 50;

            Button btn = new Button();
            btn.Text = "Calculate";
            btn.Top = 80;

            result.Top = 120;

            btn.Click += Calc;

            Controls.AddRange(new Control[] { start, end, btn, result });
        }

        void Calc(object s, EventArgs e)
        {
            var sum = OrderService.GetIncome(start.Value, end.Value);

            result.Text = "Income: " + sum;
        }
    }
}