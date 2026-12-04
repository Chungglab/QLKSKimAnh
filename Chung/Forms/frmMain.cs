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
            new frmDatPhong().Show();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmDangNhap().Show();
            this.Close();
        }

        private void đặtPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmPhong().Show();
        }

        private void loạiPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmLoaiPhong().Show();
        }

        private void nhậnPhòngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new frmNhanPhong().Show();
        }

        private void trảPhòngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmTraPhong().Show();
        }

        private void kháchHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new frmKhachHang().Show();
        }

        private void sửDụngDịchVụToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmSuDungDichVu().Show();
        }

        private void dịchVụToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new frmDichVu().Show();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {

        }
    }
}
