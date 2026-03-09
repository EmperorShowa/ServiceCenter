using ServiceCenter.Forms;
using ServiceCenter.Services;
using System;
using System.Windows.Forms;

namespace ServiceCenter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            SplashForm splash = new SplashForm();
            splash.Show();
            Application.DoEvents();

            System.Threading.Thread.Sleep(2500);

            splash.Close();

            Application.Run(new LoginForm());
        }
    }
}