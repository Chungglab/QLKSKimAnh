using System.Configuration;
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

namespace Chung.Properties
{
    public partial class frmLoaiPhong : Form
    {
        private string connectionString =
            ConfigurationManager.ConnectionStrings["QLKS"].ConnectionString;

        public frmLoaiPhong()
        {
            InitializeComponent();
        }

        private void frmLoaiPhong_Load(object sender, EventArgs e)
        {
            LoadLoaiPhong();
            LamMoi();
        }
        private void LoadLoaiPhong(string tuKhoa = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))//Hàm tải dữ liệu và kết nối SQL
                {
                    string sql = @"
                SELECT MaLoaiPhong,
                       TenLoaiPhong,
                       DonGia,
                       SoNguoiToiDa,
                       MoTa
                FROM LOAI_PHONG
                WHERE MaLoaiPhong LIKE @tk OR TenLoaiPhong LIKE @tk
                ORDER BY MaLoaiPhong";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@tk", "%" + tuKhoa + "%");//Truyền từ khóa tìm kiếm

                    DataTable dt = new DataTable();
                    da.Fill(dt);//Đưa dữ liệu lên giao diện

                    dgvLoaiPhong.DataSource = dt;
                    //Định dạng bảng hiển thị
                    dgvLoaiPhong.Columns["MaLoaiPhong"].HeaderText = "Mã loại";
                    dgvLoaiPhong.Columns["TenLoaiPhong"].HeaderText = "Tên loại phòng";
                    dgvLoaiPhong.Columns["DonGia"].HeaderText = "Đơn giá / đêm";
                    dgvLoaiPhong.Columns["SoNguoiToiDa"].HeaderText = "Số người tối đa";
                    dgvLoaiPhong.Columns["MoTa"].HeaderText = "Mô tả";
                    dgvLoaiPhong.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)//xử lý lỗi 
            {
                MessageBox.Show("Lỗi tải dữ liệu loại phòng: " + ex.Message,
                    "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string TaoMaMoi()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        @"SELECT ISNULL(MAX(CAST(SUBSTRING(MaLoaiPhong, 3, 10) AS INT)), 0)
                   FROM LOAI_PHONG
                   WHERE MaLoaiPhong LIKE 'LP[0-9][0-9]%'", conn);
                    int soMoi = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                    return "LP" + soMoi.ToString("00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mã tự động: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
        }

        private void button2_Click(object sender, EventArgs e)// sửa phải chọn một dòng trước. Sau khi kiểm tra dữ liệu,
                                                              //cập nhật dòng có mã đó trong SQL. Mã chỉ dùng để tìm đúng dòng, không được thay đổi.
        {
            // 1. Phải chọn một dòng trước (lúc đó ô Mã bị khóa)
            if (txtMaLoai.Enabled)
            {
                MessageBox.Show("Chọn loại phòng cần sửa trong bảng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 2. Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Nhập tên loại phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Giá phòng phải là số và không âm.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtSoNguoi.Text, out int soNguoi) || soNguoi <= 0)
            {
                MessageBox.Show("Số người tối đa phải là số nguyên lớn hơn 0.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"UPDATE LOAI_PHONG
                           SET TenLoaiPhong = @ten, DonGia = @gia,
                               SoNguoiToiDa = @sn, MoTa = @mt
                           WHERE MaLoaiPhong = @ma";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaLoai.Text.Trim());
                    cmd.Parameters.AddWithValue("@ten", txtTenLoai.Text.Trim());
                    cmd.Parameters.AddWithValue("@gia", donGia);
                    cmd.Parameters.AddWithValue("@sn", soNguoi);
                    cmd.Parameters.AddWithValue("@mt",
                        string.IsNullOrWhiteSpace(txtMoTa.Text)
                            ? (object)DBNull.Value : txtMoTa.Text.Trim());
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Cập nhật thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadLoaiPhong();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)// kiểm tra dữ liệu nhập, kiểm tra mã có trùng không, nếu ổn thì thêm vào SQL,
                                                              //sau đó tải lại bảng và xóa trắng các ô
        {
            // 1. Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtMaLoai.Text))
            {
                MessageBox.Show("Nhập mã loại phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaLoai.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Nhập tên loại phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenLoai.Focus();
                return;
            }
            if (!decimal.TryParse(txtDonGia.Text, out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Giá phòng phải là số và không âm.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }
            if (!int.TryParse(txtSoNguoi.Text, out int soNguoi) || soNguoi <= 0)
            {
                MessageBox.Show("Số người tối đa phải là số nguyên lớn hơn 0.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoNguoi.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 2. Kiểm tra trùng mã
                    SqlCommand cmdKiemTra = new SqlCommand(
                        "SELECT COUNT(*) FROM LOAI_PHONG WHERE MaLoaiPhong = @ma", conn);
                    cmdKiemTra.Parameters.AddWithValue("@ma", txtMaLoai.Text.Trim());

                    if ((int)cmdKiemTra.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Mã loại phòng đã tồn tại.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaLoai.Focus();
                        return;
                    }

                    // 3. Thêm vào SQL
                    string sql = @"INSERT INTO LOAI_PHONG
                           (MaLoaiPhong, TenLoaiPhong, DonGia, SoNguoiToiDa, MoTa)
                           VALUES (@ma, @ten, @gia, @sn, @mt)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaLoai.Text.Trim());
                    cmd.Parameters.AddWithValue("@ten", txtTenLoai.Text.Trim());
                    cmd.Parameters.AddWithValue("@gia", donGia);
                    cmd.Parameters.AddWithValue("@sn", soNguoi);
                    cmd.Parameters.AddWithValue("@mt",
                        string.IsNullOrWhiteSpace(txtMoTa.Text)
                            ? (object)DBNull.Value
                            : txtMoTa.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm loại phòng thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadLoaiPhong();   // tải lại bảng
                LamMoi();          // xóa trắng ô nhập
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm loại phòng: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            DataGridViewRow row = dgvLoaiPhong.Rows[e.RowIndex];

            txtMaLoai.Text = row.Cells["MaLoaiPhong"].Value.ToString();
            txtTenLoai.Text = row.Cells["TenLoaiPhong"].Value.ToString();
            txtDonGia.Text = Convert.ToDecimal(row.Cells["DonGia"].Value).ToString("0");
            txtSoNguoi.Text = row.Cells["SoNguoiToiDa"].Value.ToString();

            txtMoTa.Text = row.Cells["MoTa"].Value == DBNull.Value
                ? ""
                : row.Cells["MoTa"].Value.ToString();

            txtMaLoai.Enabled = false;   // khóa mã khi đang xem/sửa
        }
        private void LamMoi()
        {
            txtMaLoai.Text = TaoMaMoi();
            txtTenLoai.Clear();
            txtDonGia.Clear();
            txtSoNguoi.Clear();
            txtMoTa.Clear();

            txtMaLoai.Enabled = true;
            dgvLoaiPhong.ClearSelection();
            txtTenLoai.Focus();
        }
        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();   // tự gọi lại LoadLoaiPhong qua TextChanged
            LoadLoaiPhong();
            LamMoi();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Phải chọn một dòng trước
            if (txtMaLoai.Enabled)
            {
                MessageBox.Show("Chọn loại phòng cần xóa trong bảng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn xóa loại phòng " + txtMaLoai.Text + "?",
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
                        "DELETE FROM LOAI_PHONG WHERE MaLoaiPhong = @ma", conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaLoai.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadLoaiPhong();
                LamMoi();
            }
            catch (SqlException ex)
            {
                // 547 = vi phạm khóa ngoại: đang có phòng thuộc loại này
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Không thể xóa: đã có phòng thuộc loại phòng này.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message, "Thông báo lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)//sự kiện TextChanged kết hợp với câu lệnh LIKE trong SQL,Để tìm kiếm gần đúng theo từ khóa.
        {
            LoadLoaiPhong(txtTimKiem.Text.Trim());
        }
    }
}
