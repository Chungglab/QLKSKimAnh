using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chung
{
    public partial class frmKhachHang : Form
    {
        public frmKhachHang()
        {
            InitializeComponent();
        }
        private string cccdCanDangKy = "";
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            LoadDanhSachKhachHang();
            if (!string.IsNullOrEmpty(cccdCanDangKy))
            {
                txtCCCD.Text = cccdCanDangKy;
                txtHoTen.Focus();
            }
        }
        // Hàm khởi tạo nhận sẵn số CCCD từ Form Đặt phòng truyền sang
        public frmKhachHang(string cccd) : this()
        {
            cccdCanDangKy = cccd;
        }
        private void LoadDanhSachKhachHang(string tuKhoa = "")
        {
            string sql = @"SELECT MaKH, HoTen, CCCD, GioiTinh, NgaySinh, SDT, DiaChi 
                           FROM KHACHHANG 
                           WHERE HoTen LIKE @TuKhoa OR CCCD LIKE @TuKhoa OR SDT LIKE @TuKhoa
                           ORDER BY MaKH DESC";

            SqlParameter param = new SqlParameter("@TuKhoa", "%" + tuKhoa.Trim() + "%");
            dgvKhachHang.DataSource = DataProvider.ExecuteQuery(sql, param);

            // Đổi tên hiển thị tiêu đề cột (giữ nguyên Name gốc để CellClick hoạt động đúng)
            dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
            dgvKhachHang.Columns["HoTen"].HeaderText = "Họ tên";
            dgvKhachHang.Columns["CCCD"].HeaderText = "CCCD";
            dgvKhachHang.Columns["GioiTinh"].HeaderText = "Giới tính";
            dgvKhachHang.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dgvKhachHang.Columns["SDT"].HeaderText = "Số điện thoại";
            dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa chỉ";
        }
        private void LamMoiForm()
        {
            txtMaKH.Clear();
            txtHoTen.Clear();
            txtCCCD.Clear();
            rdoNam.Checked = true;
            dtpNgaySinh.Value = DateTime.Now;
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtHoTen.Focus();
        }
        private bool KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtCCCD.Text))
            {
                MessageBox.Show("Vui lòng nhập số CCCD!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCCCD.Focus();
                return false;
            }
            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraHopLe()) return;

            try
            {
                string sql = @"INSERT INTO KHACHHANG (HoTen, CCCD, GioiTinh, NgaySinh, SDT, DiaChi)
                               VALUES (@HoTen, @CCCD, @GioiTinh, @NgaySinh, @SDT, @DiaChi)";

                SqlParameter[] parameters = {
                    new SqlParameter("@HoTen", txtHoTen.Text.Trim()),
                    new SqlParameter("@CCCD", txtCCCD.Text.Trim()),
                    new SqlParameter("@GioiTinh", rdoNam.Checked ? "Nam" : "Nữ"),
                    new SqlParameter("@NgaySinh", dtpNgaySinh.Value.Date),
                    new SqlParameter("@SDT", txtSDT.Text.Trim()),
                    new SqlParameter("@DiaChi", txtDiaChi.Text.Trim())
                };

                DataProvider.ExecuteNonQuery(sql, parameters);
                MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachKhachHang();
                LamMoiForm();
            }
            catch (SqlException ex)
            {
                // Mã lỗi 2627 và 2601 là lỗi vi phạm ràng buộc UNIQUE trên cột CCCD
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Số CCCD này đã tồn tại trong hệ thống!", "Lỗi trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa dưới bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!KiemTraHopLe()) return;

            try
            {
                string sql = @"UPDATE KHACHHANG 
                               SET HoTen = @HoTen, CCCD = @CCCD, GioiTinh = @GioiTinh, 
                                   NgaySinh = @NgaySinh, SDT = @SDT, DiaChi = @DiaChi
                               WHERE MaKH = @MaKH";

                SqlParameter[] parameters = {
                    new SqlParameter("@MaKH", int.Parse(txtMaKH.Text)),
                    new SqlParameter("@HoTen", txtHoTen.Text.Trim()),
                    new SqlParameter("@CCCD", txtCCCD.Text.Trim()),
                    new SqlParameter("@GioiTinh", rdoNam.Checked ? "Nam" : "Nữ"),
                    new SqlParameter("@NgaySinh", dtpNgaySinh.Value.Date),
                    new SqlParameter("@SDT", txtSDT.Text.Trim()),
                    new SqlParameter("@DiaChi", txtDiaChi.Text.Trim())
                };

                DataProvider.ExecuteNonQuery(sql, parameters);
                MessageBox.Show("Cập nhật thông tin khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachKhachHang();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("Số CCCD này đã thuộc về khách hàng khác!", "Lỗi trùng dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM KHACHHANG WHERE MaKH = @MaKH";
                    DataProvider.ExecuteNonQuery(sql, new SqlParameter("@MaKH", int.Parse(txtMaKH.Text)));
                    MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDanhSachKhachHang();
                    LamMoiForm();
                }
                catch (SqlException ex)
                {
                    // Mã lỗi 547 là vi phạm khóa ngoại (khách đã từng đặt phòng hoặc nhận phòng)
                    if (ex.Number == 547)
                        MessageBox.Show("Không thể xóa khách hàng đã có phiếu đặt hoặc phiếu nhận phòng!", "Lỗi ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            txtTimKiem.Clear();
            LoadDanhSachKhachHang();
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadDanhSachKhachHang(txtTimKiem.Text);
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvKhachHang.Rows[e.RowIndex];
                txtMaKH.Text = row.Cells["MaKH"].Value.ToString();
                txtHoTen.Text = row.Cells["HoTen"].Value.ToString();
                txtCCCD.Text = row.Cells["CCCD"].Value.ToString();

                string gioiTinh = row.Cells["GioiTinh"].Value?.ToString();
                if (gioiTinh == "Nữ") rdoNu.Checked = true;
                else rdoNam.Checked = true;

                if (row.Cells["NgaySinh"].Value != DBNull.Value)
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

                txtSDT.Text = row.Cells["SDT"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            }
        }

        private void dgvKhachHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
