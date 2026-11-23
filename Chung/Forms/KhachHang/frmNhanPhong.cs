using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Chung
{
    public partial class frmNhanPhong : Form
    {
        private DataTable dtPhieuDat;
        public frmNhanPhong()
        {
            InitializeComponent();
        }

        private void frmNhanPhong_Load(object sender, EventArgs e)
        {
            dtpNgayNhan.Value = DateTime.Now;
            dtpNgayTraDuKien.Value = DateTime.Today.AddDays(1);
            rdoTheoPhieuDat.Checked = true;
            CapNhatCheDoNhap();
            LoadDanhSachDangO();
        }
        private void CapNhatCheDoNhap()
        {
            if (rdoTheoPhieuDat.Checked)
            {
                // Chế độ nhận từ phiếu đặt: mở cboPhieuDat, khóa chọn tay Khách hàng & Phòng
                cboPhieuDat.Enabled = true;
                cboKhachHang.Enabled = false;
                cboPhong.Enabled = false;

                LoadComboBoxKhachHang();
                LoadTatCaPhong();
                LoadComboBoxPhieuDat();
            }
            else
            {
                // Chế độ khách vãng lai: khóa cboPhieuDat, mở chọn Khách hàng & Phòng trống
                cboPhieuDat.DataSource = null;
                cboPhieuDat.Enabled = false;
                cboKhachHang.Enabled = true;
                cboPhong.Enabled = true;

                LoadComboBoxKhachHang();
                LoadPhongTrong();
            }
        }
        private void LoadComboBoxPhieuDat()
        {
            string sql = @"SELECT pd.MaPhieuDat, pd.MaKH, pd.MaPhong, pd.NgayDiDuKien,
                                  'Phieu #' + CAST(pd.MaPhieuDat AS VARCHAR) + ' - ' + kh.HoTen + ' (' + pd.MaPhong + ')' AS HienThi
                           FROM PHIEUDAT pd
                           JOIN KHACHHANG kh ON pd.MaKH = kh.MaKH
                           WHERE pd.TrangThai = 'DaDat'
                           ORDER BY pd.MaPhieuDat DESC";
            dtPhieuDat = DataProvider.ExecuteQuery(sql);
            cboPhieuDat.DataSource = dtPhieuDat;
            cboPhieuDat.DisplayMember = "HienThi";
            cboPhieuDat.ValueMember = "MaPhieuDat";

            if (dtPhieuDat.Rows.Count > 0)
                DienThongTinTuPhieuDat(0);
        }
        private void LoadComboBoxKhachHang()
        {
            string sql = "SELECT MaKH, HoTen + ' - ' + CCCD AS HienThi FROM KHACHHANG ORDER BY HoTen";
            cboKhachHang.DataSource = DataProvider.ExecuteQuery(sql);
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "MaKH";
        }
        private void LoadTatCaPhong()
        {
            string sql = "SELECT MaPhong, TenPhong FROM PHONG";
            cboPhong.DataSource = DataProvider.ExecuteQuery(sql);
            cboPhong.DisplayMember = "TenPhong";
            cboPhong.ValueMember = "MaPhong";
        }
        private void LoadPhongTrong()
        {
            string sql = "SELECT MaPhong, TenPhong FROM PHONG WHERE TinhTrang = 'Trong'";
            cboPhong.DataSource = DataProvider.ExecuteQuery(sql);
            cboPhong.DisplayMember = "TenPhong";
            cboPhong.ValueMember = "MaPhong";
        }
        private void DienThongTinTuPhieuDat(int index)
        {
            if (dtPhieuDat != null && index >= 0 && index < dtPhieuDat.Rows.Count)
            {
                DataRow r = dtPhieuDat.Rows[index];
                cboKhachHang.SelectedValue = Convert.ToInt32(r["MaKH"]);
                cboPhong.SelectedValue = r["MaPhong"].ToString();
                dtpNgayTraDuKien.Value = Convert.ToDateTime(r["NgayDiDuKien"]);
            }
        }
        private void LoadDanhSachDangO()
        {
            string sql = @"SELECT pn.MaPhieuNhan, pn.MaPhieuDat, kh.HoTen, pn.MaPhong, 
                                  pn.NgayNhan, pn.NgayTraDuKien, pn.TrangThai
                           FROM PHIEUNHAN pn
                           JOIN KHACHHANG kh ON pn.MaKH = kh.MaKH
                           WHERE pn.TrangThai = 'DangO'
                           ORDER BY pn.MaPhieuNhan DESC";
            dgvPhieuNhan.DataSource = DataProvider.ExecuteQuery(sql);

            // Đổi tên tiêu đề cột sang tiếng Việt có dấu
            dgvPhieuNhan.Columns["MaPhieuNhan"].HeaderText = "Mã phiếu nhận";
            dgvPhieuNhan.Columns["MaPhieuDat"].HeaderText = "Mã phiếu đặt";
            dgvPhieuNhan.Columns["HoTen"].HeaderText = "Khách hàng";
            dgvPhieuNhan.Columns["MaPhong"].HeaderText = "Mã phòng";
            dgvPhieuNhan.Columns["NgayNhan"].HeaderText = "Ngày nhận";
            dgvPhieuNhan.Columns["NgayTraDuKien"].HeaderText = "Ngày trả dự kiến";
            dgvPhieuNhan.Columns["TrangThai"].HeaderText = "Trạng thái";
        }

        private void rdoTheoPhieuDat_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatCheDoNhap();
        }

        private void cboPhieuDat_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhieuDat.SelectedIndex >= 0)
                DienThongTinTuPhieuDat(cboPhieuDat.SelectedIndex);
        }

        private void btnNhanPhong_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue == null || cboPhong.SelectedValue == null)
            {
                MessageBox.Show("Chưa có đủ thông tin khách hàng hoặc phòng để nhận!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rdoTheoPhieuDat.Checked && cboPhieuDat.SelectedValue == null)
            {
                MessageBox.Show("Hiện không có phiếu đặt nào chờ nhận!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpNgayTraDuKien.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Ngày trả dự kiến không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maKH = Convert.ToInt32(cboKhachHang.SelectedValue);
            string maPhong = cboPhong.SelectedValue.ToString();
            object maPhieuDat = rdoTheoPhieuDat.Checked ? cboPhieuDat.SelectedValue : DBNull.Value;

            using (SqlConnection conn = DataProvider.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Tạo phiếu nhận phòng mới (MaPhieuDat là NULL nếu khách vãng lai)
                    string sqlInsert = @"INSERT INTO PHIEUNHAN (MaPhieuDat, MaKH, MaPhong, NgayNhan, NgayTraDuKien, TrangThai)
                                         VALUES (@MaPhieuDat, @MaKH, @MaPhong, GETDATE(), @NgayTraDuKien, 'DangO')";
                    using (SqlCommand cmd1 = new SqlCommand(sqlInsert, conn, tran))
                    {
                        cmd1.Parameters.AddWithValue("@MaPhieuDat", maPhieuDat);
                        cmd1.Parameters.AddWithValue("@MaKH", maKH);
                        cmd1.Parameters.AddWithValue("@MaPhong", maPhong);
                        cmd1.Parameters.AddWithValue("@NgayTraDuKien", dtpNgayTraDuKien.Value.Date);
                        cmd1.ExecuteNonQuery();
                    }

                    // 2. Nếu nhận từ phiếu đặt -> cập nhật PHIEUDAT.TrangThai = 'DaNhan'
                    if (rdoTheoPhieuDat.Checked)
                    {
                        string sqlUpdatePD = "UPDATE PHIEUDAT SET TrangThai = 'DaNhan' WHERE MaPhieuDat = @MaPhieuDat";
                        using (SqlCommand cmd2 = new SqlCommand(sqlUpdatePD, conn, tran))
                        {
                            cmd2.Parameters.AddWithValue("@MaPhieuDat", maPhieuDat);
                            cmd2.ExecuteNonQuery();
                        }
                    }

                    // 3. Cập nhật tình trạng phòng sang 'DangO'
                    string sqlUpdatePhong = "UPDATE PHONG SET TinhTrang = 'DangO' WHERE MaPhong = @MaPhong";
                    using (SqlCommand cmd3 = new SqlCommand(sqlUpdatePhong, conn, tran))
                    {
                        cmd3.Parameters.AddWithValue("@MaPhong", maPhong);
                        cmd3.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Nhận phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CapNhatCheDoNhap();
                    LoadDanhSachDangO();
                }
                catch (SqlException ex)
                {
                    tran.Rollback();
                    // Bắt lỗi Unique Index UX_PHIEUNHAN_PHONG_DANGO nếu phòng đang có người ở
                    if (ex.Number == 2601 || ex.Number == 2627)
                        MessageBox.Show("Phòng này hiện đang có khách ở!", "Lỗi trùng phòng", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    else
                        MessageBox.Show("Lỗi SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        
    }
}
