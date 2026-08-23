using System;
using System.Windows.Forms;
using SmartPOS_System.Forms;

namespace SmartPOS_System
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}