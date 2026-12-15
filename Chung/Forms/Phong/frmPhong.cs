using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chung.Forms.Phong
{
    public partial class frmPhong : Form
    {
        private string connectionString =//Kết nối cơ sở dữ liệu
        ConfigurationManager.ConnectionStrings["QLKS"].ConnectionString;
        private const string GoiYTimKiem = "⌕ Nhập mã hoặc tên loại phòng...";
        public frmPhong()
        {
            InitializeComponent();
        }
        private void LoadTinhTrang()//	Tạo danh sách tình trạng phòng
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Ma", typeof(string));
            dt.Columns.Add("Ten", typeof(string));

            dt.Rows.Add("Trong", "Trống");
            dt.Rows.Add("DaDat", "Đã đặt");
            dt.Rows.Add("DangO", "Đang ở");
            dt.Rows.Add("DangDon", "Đang dọn");

            cboTinhTrang.DisplayMember = "Ten";
            cboTinhTrang.ValueMember = "Ma";
            cboTinhTrang.DataSource = dt;
        }
        private void LoadLoaiPhong()//	Tải danh sách loại phòng vào ComboBox
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = @"SELECT MaLoaiPhong,
                                  MaLoaiPhong + N' - ' + TenLoaiPhong AS TenHienThi,
                                  DonGia,
                                  SoNguoiToiDa
                           FROM LOAI_PHONG
                           ORDER BY MaLoaiPhong";
                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cboLoaiPhong.DataSource = dt;
                    cboLoaiPhong.DisplayMember = "TenHienThi";   // hiện: LP01 - Phòng đơn
                    cboLoaiPhong.ValueMember = "MaLoaiPhong";    // giá trị thật: LP01
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải loại phòng: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadPhong(string tuKhoa = "")//Tải danh sách phòng lên bảng
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string sql = @"
                SELECT P.MaPhong,
                       P.TenPhong,
                       P.MaLoaiPhong,
                       L.TenLoaiPhong,
                       P.Tang,
                       P.TinhTrang,
                       CASE P.TinhTrang
                            WHEN 'Trong'   THEN N'Trống'
                            WHEN 'DaDat'   THEN N'Đã đặt'
                            WHEN 'DangO'   THEN N'Đang ở'
                            WHEN 'DangDon' THEN N'Đang dọn'
                       END AS TinhTrangHienThi,
                       P.GhiChu,
                       L.DonGia,
                       L.SoNguoiToiDa
                FROM PHONG P
                JOIN LOAI_PHONG L ON P.MaLoaiPhong = L.MaLoaiPhong
                WHERE P.MaPhong LIKE @tk
                   OR P.TenPhong LIKE @tk
                   OR L.TenLoaiPhong LIKE @tk
                ORDER BY P.MaPhong";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    da.SelectCommand.Parameters.AddWithValue("@tk", "%" + tuKhoa + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvPhong.DataSource = dt;

                    // Ẩn 2 cột chỉ dùng cho code (mã loại phòng, mã tình trạng)
                    dgvPhong.Columns["MaLoaiPhong"].Visible = false;
                    dgvPhong.Columns["TinhTrang"].Visible = false;

                    // Tiêu đề cột tiếng Việt
                    dgvPhong.Columns["MaPhong"].HeaderText = "Mã phòng";
                    dgvPhong.Columns["TenPhong"].HeaderText = "Tên phòng";
                    dgvPhong.Columns["TenLoaiPhong"].HeaderText = "Loại phòng";
                    dgvPhong.Columns["Tang"].HeaderText = "Tầng";
                    dgvPhong.Columns["TinhTrangHienThi"].HeaderText = "Tình trạng";
                    dgvPhong.Columns["GhiChu"].HeaderText = "Ghi chú";
                    dgvPhong.Columns["DonGia"].HeaderText = "Giá / đêm";
                    dgvPhong.Columns["SoNguoiToiDa"].HeaderText = "Sức chứa";

                    // Định dạng
                    dgvPhong.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                    dgvPhong.Columns["Tang"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                    dgvPhong.Columns["TinhTrangHienThi"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                    dgvPhong.Columns["SoNguoiToiDa"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách phòng: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private string TaoMaMoi()   // Tạo mã phòng mới theo tầng
        {
            try
            {
                int tang = (int)nudTang.Value;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        @"SELECT ISNULL(MAX(CAST(RIGHT(MaPhong, 2) AS INT)), 0)
                  FROM PHONG
                  WHERE MaPhong LIKE @mau", conn);
                    cmd.Parameters.AddWithValue("@mau", "P" + tang + "[0-9][0-9]");

                    int soMoi = Convert.ToInt32(cmd.ExecuteScalar()) + 1;
                    return "P" + tang + soMoi.ToString("00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo mã tự động: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "";
            }
        }
        private void LamMoi()
        {
            txtTenPhong.Clear();
            txtGhiChu.Clear();

            if (cboLoaiPhong.Items.Count > 0) cboLoaiPhong.SelectedIndex = 0;
            if (cboTinhTrang.Items.Count > 0) cboTinhTrang.SelectedIndex = 0;

            txtMaPhong.Enabled = true;
            nudTang.Value = nudTang.Minimum;
            txtMaPhong.Text = TaoMaMoi();
            dgvPhong.ClearSelection();
            txtTenPhong.Focus();
        }
        private string LayTuKhoa()
        {
            string tk = txtTimKiem.Text.Trim();
            if (tk == GoiYTimKiem) return "";   // đang là chữ gợi ý thì coi như trống
            return tk;
        }
        private void HienThongTinLoaiPhong()
        {
            DataRowView dong = cboLoaiPhong.SelectedItem as DataRowView;
            if (dong == null)
            {
                txtGia.Clear();
                txtSucChua.Clear();
                return;
            }

            decimal gia = Convert.ToDecimal(dong["DonGia"]);
            txtGia.Text = gia.ToString("N0") + " VNĐ";
            txtSucChua.Text = dong["SoNguoiToiDa"].ToString() + " người";
        }
        private void frmPhong_Load(object sender, EventArgs e)//Khi mở Form – frmPhong_Load()
        {
            LoadLoaiPhong();
            LoadTinhTrang();

            if (cboTinhTrang.Items.Count > 0)
                cboTinhTrang.SelectedIndex = 0;

            HienThongTinLoaiPhong();
            LoadPhong();
            LamMoi();
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            // 0. Đang chọn một dòng thì không thêm (tránh nhầm với sửa)
            if (!txtMaPhong.Enabled)
            {
                MessageBox.Show("Bấm Làm mới trước khi thêm phòng mới.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 1. Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtMaPhong.Text))
            {
                MessageBox.Show("Nhập mã phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaPhong.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
            {
                MessageBox.Show("Nhập tên phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhong.Focus();
                return;
            }
            if (cboLoaiPhong.SelectedValue == null)
            {
                MessageBox.Show("Chọn loại phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLoaiPhong.Focus();
                return;
            }
            if (cboTinhTrang.SelectedValue == null)
            {
                MessageBox.Show("Chọn tình trạng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTinhTrang.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 2. Kiểm tra trùng mã phòng
                    SqlCommand cmdKiemTra = new SqlCommand(
                        "SELECT COUNT(*) FROM PHONG WHERE MaPhong = @ma", conn);
                    cmdKiemTra.Parameters.AddWithValue("@ma", txtMaPhong.Text.Trim());

                    if ((int)cmdKiemTra.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("Mã phòng đã tồn tại.", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMaPhong.Focus();
                        return;
                    }

                    // 3. Thêm vào SQL
                    string sql = @"INSERT INTO PHONG
                           (MaPhong, TenPhong, MaLoaiPhong, Tang, TinhTrang, GhiChu)
                           VALUES (@ma, @ten, @loai, @tang, @tt, @gc)";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaPhong.Text.Trim());
                    cmd.Parameters.AddWithValue("@ten", txtTenPhong.Text.Trim());
                    cmd.Parameters.AddWithValue("@loai", cboLoaiPhong.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@tang", (int)nudTang.Value);
                    cmd.Parameters.AddWithValue("@tt", cboTinhTrang.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@gc",
                        string.IsNullOrWhiteSpace(txtGhiChu.Text)
                            ? (object)DBNull.Value
                            : txtGhiChu.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm phòng thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPhong();   // tải lại bảng
                LamMoi();      // xóa trắng ô nhập
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm phòng: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)//Hiển thị lại chữ gợi ý nếu rời ô mà chưa nhập gì
        {
            // Rời khỏi ô mà còn trống thì hiện lại chữ gợi ý
            if (string.IsNullOrWhiteSpace(txtTimKiem.Text))
            {
                txtTimKiem.Text = GoiYTimKiem;
                txtTimKiem.ForeColor = Color.Gray;
            }
        }

        private void txtTimKiem_Enter(object sender, EventArgs e)//Xóa chữ gợi ý khi ô tìm kiếm nhận
        {
            // Bấm vào ô thì xóa chữ gợi ý
            if (txtTimKiem.Text == GoiYTimKiem)
            {
                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }

        private void cboLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
         HienThongTinLoaiPhong();
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

            txtMaPhong.Enabled = false;   // khóa TRƯỚC khi gán các ô khác (dòng mới thêm)
            DataGridViewRow row = dgvPhong.Rows[e.RowIndex];

            txtMaPhong.Text = row.Cells["MaPhong"].Value.ToString();
            txtTenPhong.Text = row.Cells["TenPhong"].Value.ToString();

            // Chọn đúng loại phòng và tình trạng bằng MÃ (cột ẩn)
            cboLoaiPhong.SelectedValue = row.Cells["MaLoaiPhong"].Value.ToString();
            cboTinhTrang.SelectedValue = row.Cells["TinhTrang"].Value.ToString();

            // Tầng có thể NULL trong SQL, và phải nằm trong khoảng của ô Tầng
            if (row.Cells["Tang"].Value == DBNull.Value)
            {
                nudTang.Value = nudTang.Minimum;
            }
            else
            {
                decimal tang = Convert.ToDecimal(row.Cells["Tang"].Value);
                if (tang < nudTang.Minimum) tang = nudTang.Minimum;
                if (tang > nudTang.Maximum) tang = nudTang.Maximum;
                nudTang.Value = tang;
            }

            txtGhiChu.Text = row.Cells["GhiChu"].Value == DBNull.Value
                ? ""
                : row.Cells["GhiChu"].Value.ToString();

            txtMaPhong.Enabled = false;   // khóa mã phòng (khóa chính) khi đang xem hoặc sửa
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = GoiYTimKiem;       // đặt lại chữ gợi ý
            txtTimKiem.ForeColor = Color.Gray;
            LoadPhong();
            LamMoi();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // 1. Phải chọn một phòng trong bảng trước (lúc đó ô Mã phòng bị khóa)
            if (txtMaPhong.Enabled)
            {
                MessageBox.Show("Chọn phòng cần sửa trong bảng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtTenPhong.Text))
            {
                MessageBox.Show("Nhập tên phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhong.Focus();
                return;
            }
            if (cboLoaiPhong.SelectedValue == null)
            {
                MessageBox.Show("Chọn loại phòng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLoaiPhong.Focus();
                return;
            }
            if (cboTinhTrang.SelectedValue == null)
            {
                MessageBox.Show("Chọn tình trạng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTinhTrang.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string sql = @"UPDATE PHONG
                           SET TenPhong    = @ten,
                               MaLoaiPhong = @loai,
                               Tang        = @tang,
                               TinhTrang   = @tt,
                               GhiChu      = @gc
                           WHERE MaPhong = @ma";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaPhong.Text.Trim());
                    cmd.Parameters.AddWithValue("@ten", txtTenPhong.Text.Trim());
                    cmd.Parameters.AddWithValue("@loai", cboLoaiPhong.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@tang", (int)nudTang.Value);
                    cmd.Parameters.AddWithValue("@tt", cboTinhTrang.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@gc",
                        string.IsNullOrWhiteSpace(txtGhiChu.Text)
                            ? (object)DBNull.Value
                            : txtGhiChu.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cập nhật phòng thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPhong();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật phòng: " + ex.Message, "Thông báo lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Phải chọn một phòng trong bảng trước
            if (txtMaPhong.Enabled)
            {
                MessageBox.Show("Chọn phòng cần xóa trong bảng.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Không cho xóa phòng đang có khách hoặc đã được đặt
            string tinhTrang = cboTinhTrang.SelectedValue.ToString();
            if (tinhTrang == "DangO" || tinhTrang == "DaDat")
            {
                MessageBox.Show("Không thể xóa phòng đang có khách hoặc đã được đặt.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Hỏi xác nhận
            DialogResult kq = MessageBox.Show(
                "Bạn có chắc muốn xóa phòng " + txtMaPhong.Text + "?",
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
                        "DELETE FROM PHONG WHERE MaPhong = @ma", conn);
                    cmd.Parameters.AddWithValue("@ma", txtMaPhong.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Xóa phòng thành công.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadPhong();
                LamMoi();
            }
            catch (SqlException ex)
            {
                // 547 = vi phạm khóa ngoại: phòng đã có phiếu đặt hoặc phiếu nhận
                if (ex.Number == 547)
                {
                    MessageBox.Show(
                        "Không thể xóa: phòng này đã có phiếu đặt hoặc phiếu nhận phòng.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Lỗi xóa phòng: " + ex.Message, "Thông báo lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)//Thực hiện tìm kiếm dữ liệu
        {
            string tuKhoa = LayTuKhoa();
            LoadPhong(tuKhoa);

            if (dgvPhong.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy phòng nào phù hợp.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                dgvPhong.ClearSelection();   // bỏ tô xanh dòng đầu tiên
            }
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)//Hỗ trợ tìm kiếm bằng phím Enter
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // chặn tiếng "ding" của Windows
                btnTimKiem.PerformClick();   // giống như bấm nút Tìm kiếm
            }
        }

        private void nudTang_ValueChanged(object sender, EventArgs e)
        {
            if (txtMaPhong.Enabled)           // chỉ khi đang ở chế độ thêm mới
                txtMaPhong.Text = TaoMaMoi();
        }
    }
}
