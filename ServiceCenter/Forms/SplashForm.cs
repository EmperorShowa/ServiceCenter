using System;
using System.Windows.Forms;

namespace ServiceCenter.Forms
{
    public class SplashForm : Form
    {
        public SplashForm()
        {
            Width = 400;
            Height = 200;

            Label label = new Label();

            label.Text = "Система управления сервисным центром";
            label.Dock = DockStyle.Fill;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            label.Font = new System.Drawing.Font("Arial", 18);

            Controls.Add(label);
        }
    }
}