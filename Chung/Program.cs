using Chung.Forms;
using Chung.Forms.Phong;
using Chung.Properties;
using System;
using System.Windows.Forms;

namespace Chung
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmLoaiPhong());
        }
    }
}