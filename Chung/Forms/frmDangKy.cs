using Chung.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chung.Forms
{
    public partial class frmDangKy : Form
    {
        public frmDangKy()
        {
            InitializeComponent();
        }
        private bool KiemTra()
        {
            errorProvider1.Clear();
            bool ok = true;
            string user = txtTenDangNhap.Text.Trim();
            if (user.Length < 3)
            {
                errorProvider1.SetError(txtTenDangNhap, "Tên đăng nhập phải từ 3 ký tự!");
                ok = false;
            }
            else
            {
                object n = DataProvider.ExecuteScalar(
                    "select count(*) from nguoidung where tendangnhap = @u",
                    new SqlParameter("@u", user));
                if (Convert.ToInt32(n) > 0)
                {
                    errorProvider1.SetError(txtTenDangNhap, "Tên đăng nhập đã tồn tại!");
                    ok = false;

                }
            }
            if (txtMatKhau.Text.Length < 6)
            {
                errorProvider1.SetError(txtMatKhau, "Mật khẩu tối thiểu 6 ký tự");
                ok = false;
            }
            if (txtNhapLai.Text != txtMatKhau.Text)
            {
                errorProvider1.SetError(txtNhapLai, "Không khớp");
                ok = false;
            }
            if (txtHoTen.Text.Trim() == "")
            {
                errorProvider1.SetError(txtHoTen, "Vui lòng nhập họ tên");
                ok = false;
            }
            
            return ok;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (!KiemTra()) return;

            DataProvider.ExecuteNonQuery(
                "insert into nguoidung (TenDangNhap, MatKhau, HoTen, Quyen, GioiTinh ) " +
                "values (@u, @p, @h, 'NhanVien', @g, @e)",
                new SqlParameter("@u", txtTenDangNhap.Text.Trim()),
                new SqlParameter("@p", MatKhauHelper.Hash(txtMatKhau.Text)),
                new SqlParameter("@h", txtHoTen.Text.Trim()),
                new SqlParameter("@g", rdoNam.Checked ? "Nam" : "Nữ"));


            MessageBox.Show("Đăng ký thành công!");
            this.Close();
        }

        private void lblVaiTro_Click(object sender, EventArgs e)
        {

        }
    }
}
