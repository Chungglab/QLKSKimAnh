<<<<<<< HEAD
﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
=======
﻿using System;// chứa string, int, decimal, DateTime
using System.Collections.Generic;// để nhập (import) namespace chứa các cấu trúc dữ liệu tập hợp dạng generic ví dụ như List<T>, Dictionary<TKey, TValue>
using System.ComponentModel;//thư viện hỗ trợ thiết kế điều khiển (control/component) và xử lý sự kiện trên WinForms.
>>>>>>> 28f8cfed81878fd4f2cae795dcabe1c739ef987a
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
<<<<<<< HEAD
using System.Windows.Forms;

namespace Chung.Forms.Phong
{
    public partial class frmDichVu : Form
    {
        private string connectionString =
        ConfigurationManager.ConnectionStrings["QLKS"].ConnectionString;
        private const string GoiYTimKiem = "⌕ Nhập mã hoặc tên dịch vụ...";
        public frmDichVu()
        {
            InitializeComponent();
        }
=======
using System.Windows.Forms;//Thư viện cốt lõi tạo giao diện WinForms (Form, Button, TextBox, ComboBox, DataGridView, MessageBox

namespace Chung.Forms.Phong
{
    public partial class frmDichVu : Form//các lớp/form khác trong cùng dự án (hoặc dự án tham chiếu tới) đều có thể tạo và mở frmDichVu
    {
        private string connectionString =//private: Chỉ dùng nội bộ bên trong lớp frmDichVu
        ConfigurationManager.ConnectionStrings["QLKS"].ConnectionString;
        //Tìm chuỗi kết nối có tên "QLKS" trong file cấu hình (App.config của dự án) và lấy thuộc tính .ConnectionString.
        private const string GoiYTimKiem = "⌕ Nhập mã hoặc tên dịch vụ...";//Làm chữ gợi ý (placeholder) cho ô tìm kiếm txtTimKiem
        public frmDichVu()//hàm khời tạo
        {
            InitializeComponent();
        }
        //chạy đầu tiên khi mở Form. Lệnh InitializeComponent() (bên file .Designer.cs) dựng toàn bộ giao diện và gắn các sự kiện trước khi form hiện ra
>>>>>>> 28f8cfed81878fd4f2cae795dcabe1c739ef987a
        private void LoadDichVu(string tuKhoa = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = @"SELECT MaDV, TenDV, DonGia, DonViTinh
                           FROM DICHVU
                           WHERE MaDV LIKE @tk OR TenDV LIKE @tk
                           ORDER BY MaDV";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@tk", "%" + tuKhoa + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvDichVu.DataSource = dt;

                    // Tiêu đề cột tiếng Việt
                    dgvDichVu.Columns["MaDV"].HeaderText = "Mã dịch vụ";
                    dgvDichVu.Columns["TenDV"].HeaderText = "Tên dịch vụ";
                    dgvDichVu.Columns["DonGia"].HeaderText = "Đơn giá";
                    dgvDichVu.Columns["DonViTinh"].HeaderText = "Đơn vị tính";

                    // Định dạng
                    dgvDichVu.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                    dgvDichVu.Columns["DonGia"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                    dgvDichVu.Columns["MaDV"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                    dgvDichVu.Columns["DonViTinh"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách dịch vụ: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadDonViTinh()
        {
            try
            {
                cboDonViTinh.Items.Clear();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = @"SELECT DISTINCT DonViTinh
                           FROM DICHVU
                           WHERE DonViTinh IS NOT NULL AND DonViTinh <> ''
                           ORDER BY DonViTinh";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    foreach (DataRow dong in dt.Rows)
                    {
                        cboDonViTinh.Items.Add(dong["DonViTinh"].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải đơn vị tính: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LamMoi()
        {
            txtMaDV.Clear();
            txtTenDV.Clear();
            txtDonGia.Clear();
            cboDonViTinh.SelectedIndex = -1;   // bỏ chọn
            cboDonViTinh.Text = "";            // xóa chữ đã gõ tay (nếu có)

            txtMaDV.Enabled = true;            // mở khóa để nhập mã dịch vụ mới
            dgvDichVu.ClearSelection();        // bỏ tô xanh dòng đang chọn
            txtMaDV.Focus();
        }
        private string LayTuKhoa()
        {
            string tk = txtTimKiem.Text.Trim();
            if (tk == GoiYTimKiem) return "";   // đang là chữ gợi ý thì coi như trống
            return tk;
        }
        private void frmDichVu_Load(object sender, EventArgs e)
        {
            LoadDonViTinh();
            LoadDichVu();
            LamMoi();
        }

        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            DataGridViewRow row = dgvDichVu.Rows[e.RowIndex];

            txtMaDV.Text = row.Cells["MaDV"].Value.ToString();
            txtTenDV.Text = row.Cells["TenDV"].Value.ToString();
            txtDonGia.Text = Convert.ToDecimal(row.Cells["DonGia"].Value).ToString("0");

            cboDonViTinh.Text = row.Cells["DonViTinh"].Value == DBNull.Value
                ? ""
                : row.Cells["DonViTinh"].Value.ToString();

            txtMaDV.Enabled = false;   // khóa mã (khóa chính) khi đang xem hoặc sửa
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            // Rời khỏi ô mà còn trống thì hiện lại chữ gợi ý
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                txtTimKiem.Text = GoiYTimKiem;
                txtTimKiem.ForeColor = Color.Gray;
            }
        }

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            // Bấm vào ô thì xóa chữ gợi ý
            if (txtTimKiem.Text == GoiYTimKiem)
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }

<<<<<<< HEAD
        private void btnThem_Click(object sender, EventArgs e)
=======
        private void btnThem_Click(object sender, EventArgs e)// Kiểm tra trùng mã
>>>>>>> 28f8cfed81878fd4f2cae795dcabe1c739ef987a
        {
            // 0. Đang chọn một dòng thì không thêm (tránh nhầm với sửa)
            if (!txtMaDV.Enabled)
            {
                MessageBox.Show("Bấm Làm mới trước khi thêm dịch vụ mới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 1. Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtMaDV.Text))
            {
                MessageBox.Show("Nhập mã dịch vụ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaDV.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenDV.Text))
            {
                MessageBox.Show("Nhập tên dịch vụ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDV.Focus();
                return;
            }
            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá phải là số và không âm.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 2. Kiểm tra trùng mã dịch vụ
                    SqlCommand cmdKiemTra = new SqlCommand(
                        "SELECT COUNT(*) FROM DICHVU WHERE MaDV = @ma", conn);
                    cmdKiemTra.Parameters.AddWithValue("@ma", txtMaDV.Text.Trim());

                    if ((int)cmdKiemTra.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Mã dịch vụ đã tồn tại.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaDV.Focus();
                        return;
                    }

                    // 3. Thêm vào SQL
                    string sql = @"INSERT INTO DICHVU (MaDV, TenDV, DonGia, DonViTinh)
                           VALUES (@ma, @ten, @gia, @dvt)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaDV.Text.Trim());
                    cmd.Parameters.AddWithValue("@ten", txtTenDV.Text.Trim());
                    cmd.Parameters.AddWithValue("@gia", donGia);
                    cmd.Parameters.AddWithValue("@dvt",
                        string.IsNullOrWhiteSpace(cboDonViTinh.Text)
                            ? (object)DBNull.Value
                            : cboDonViTinh.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm dịch vụ thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDichVu();       // tải lại bảng
                LoadDonViTinh();    // cập nhật gợi ý nếu có đơn vị tính mới
                LamMoi();           // xóa trắng ô nhập
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dịch vụ: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtDonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;   // chặn mọi ký tự không phải chữ số
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = GoiYTimKiem;
            txtTimKiem.ForeColor = Color.Gray;
            LoadDichVu();
            LamMoi();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // 1. Phải chọn một dịch vụ trong bảng trước (lúc đó ô Mã bị khóa)
            if (txtMaDV.Enabled)
            {
                MessageBox.Show("Chọn dịch vụ cần sửa trong bảng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtTenDV.Text))
            {
                MessageBox.Show("Nhập tên dịch vụ.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDV.Focus();
                return;
            }
            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá phải là số và không âm.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"UPDATE DICHVU
                           SET TenDV     = @ten,
                               DonGia    = @gia,
                               DonViTinh = @dvt
                           WHERE MaDV = @ma";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaDV.Text.Trim());
                    cmd.Parameters.AddWithValue("@ten", txtTenDV.Text.Trim());
                    cmd.Parameters.AddWithValue("@gia", donGia);
                    cmd.Parameters.AddWithValue("@dvt",
                        string.IsNullOrWhiteSpace(cboDonViTinh.Text)
                            ? (object)DBNull.Value
                            : cboDonViTinh.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cập nhật dịch vụ thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDichVu();
                LoadDonViTinh();   // cập nhật gợi ý nếu có đơn vị tính mới
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật dịch vụ: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Phải chọn một dịch vụ trong bảng trước
            if (txtMaDV.Enabled)
            {
                MessageBox.Show("Chọn dịch vụ cần xóa trong bảng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn xóa dịch vụ " + txtTenDV.Text + "?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (kq != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM DICHVU WHERE MaDV = @ma", conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaDV.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa dịch vụ thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDichVu();
                LoadDonViTinh();   // đơn vị tính không còn dịch vụ nào dùng sẽ biến mất khỏi gợi ý
                LamMoi();
            }
            catch (SqlException ex)
            {
                // 547 = vi phạm khóa ngoại: dịch vụ đã được khách sử dụng
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Không thể xóa: dịch vụ này đã được khách sử dụng.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi xóa dịch vụ: " + ex.Message, "Thông báo lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = LayTuKhoa();
            LoadDichVu(tuKhoa);

            if (dgvDichVu.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy dịch vụ nào phù hợp.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dgvDichVu.ClearSelection();   // bỏ tô xanh dòng đầu tiên
            }
        }
        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // chặn tiếng "ding" của Windows
                btnTimKiem.PerformClick();   // giống như bấm nút Tìm kiếm
            }
        }
    }
}
