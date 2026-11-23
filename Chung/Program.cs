using System;
using System.Windows.Forms;
using Chung.Forms;
using Chung.Forms.Phong;

namespace Chung
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmDangNhap());
        }
    }
}