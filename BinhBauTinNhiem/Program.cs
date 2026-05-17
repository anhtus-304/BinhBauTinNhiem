using System;
using System.Windows.Forms;
using BinhBauTinNhiem.GUI;

namespace BinhBauTinNhiem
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