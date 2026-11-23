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
        private string connectionString =
        ConfigurationManager.ConnectionStrings["QLKS"].ConnectionString;
        private const string GoiYTimKiem = "⌕ Nhập mã hoặc tên loại phòng...";
        public frmPhong()
        {
            InitializeComponent();
        }
        private void LoadTinhTrang()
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
        private void LoadLoaiPhong()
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
        private void LoadPhong(string tuKhoa = "")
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
        private void frmPhong_Load(object sender, EventArgs e)
        {
            LoadLoaiPhong();
            LoadTinhTrang();

            if (cboTinhTrang.Items.Count > 0)
                cboTinhTrang.SelectedIndex = 0;

            HienThongTinLoaiPhong();
            LoadPhong();
        }
        private void nudTang_ValueChanged(object sender, EventArgs e)
        {

        }
        private void btnThem_Click(object sender, EventArgs e)
        {

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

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
        private void txtGhiChu_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cboLoaiPhong_Enter(object sender, EventArgs e)
        {

        }

        private void cboLoaiPhong_SelectedIndexChanged(object sender, EventArgs e)
        {
         HienThongTinLoaiPhong();
        }

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;   // bấm vào dòng tiêu đề thì bỏ qua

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
    }
}
