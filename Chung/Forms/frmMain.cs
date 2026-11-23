using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Chung.Forms.Phong;
using Chung.Properties;

namespace Chung.Forms
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

         private void đặtPhòngToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            new frmDatPhong().ShowDialog();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmDangNhap().ShowDialog();
            this.Close();
        }

        private void đặtPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmPhong().ShowDialog();
        }

        private void loạiPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmLoaiPhong().ShowDialog();
        }

        private void nhậnPhòngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new frmNhanPhong().ShowDialog();
        }

        private void trảPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmTraPhong().ShowDialog();
        }

        private void kháchHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new frmKhachHang().ShowDialog();
        }

        private void sửDụngDịchVụToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmSuDungDichVu().ShowDialog();
        }
    }
}
