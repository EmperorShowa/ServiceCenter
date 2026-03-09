using System;
using System.Windows.Forms;
using ServiceCenter.Services;

namespace ServiceCenter.Forms
{
    public class LoginForm : Form
    {
        TextBox login = new TextBox();
        TextBox password = new TextBox();

        public LoginForm()
        {
            Text = "Login";

            Label l1 = new Label() { Text = "Login", Top = 20, Left = 20 };
            Label l2 = new Label() { Text = "Password", Top = 60, Left = 20 };

            login.Top = 20;
            login.Left = 100;

            password.Top = 60;
            password.Left = 100;
            password.PasswordChar = '*';

            Button btn = new Button();
            btn.Text = "Login";
            btn.Top = 100;
            btn.Left = 100;

            btn.Click += LoginClick;

            Controls.AddRange(new Control[] { l1, l2, login, password, btn });

            FileManager.Init();
        }

        private void LoginClick(object sender, EventArgs e)
        {
            var user = UserService.Login(login.Text, password.Text);

            if (user == null)
            {
                MessageBox.Show("Wrong login");
                return;
            }

            Hide();
            new MainForm().Show();
        }
    }
}