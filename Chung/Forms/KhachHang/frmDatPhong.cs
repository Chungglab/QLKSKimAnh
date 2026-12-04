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
    public partial class frmDatPhong : Form
    {
        public frmDatPhong()
        {
            InitializeComponent();
        }
        private void frmDatPhong_Load(object sender, EventArgs e)
        {
            dtpNgayDen.Value = DateTime.Today;
            dtpNgayDi.Value = DateTime.Today.AddDays(1);
            LoadComboBoxKhachHang();
            LoadComboBoxPhongTrong();
            LoadDanhSachPhieuDat();
        }
        private void LoadComboBoxKhachHang()
        {
            string sql = "SELECT MaKH, HoTen + ' - ' + CCCD AS HienThi FROM KHACHHANG ORDER BY HoTen";
            DataTable dt = DataProvider.ExecuteQuery(sql);
            cboKhachHang.DataSource = dt;
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "MaKH";
        }
        private void LoadComboBoxPhongTrong()
        {
            // Chỉ lấy các phòng có TinhTrang = 'Trong'
            string sql = @"SELECT p.MaPhong, 
                                  CONCAT(ISNULL(p.TenPhong, p.MaPhong), N' (', lp.TenLoaiPhong, N' - ', FORMAT(lp.DonGia, 'N0'), N' đ)') AS HienThi
                           FROM PHONG p
                           JOIN LOAI_PHONG lp ON p.MaLoaiPhong = lp.MaLoaiPhong
                           WHERE p.TinhTrang = 'Trong'
                           ORDER BY p.MaPhong";
            DataTable dt = DataProvider.ExecuteQuery(sql);
            cboPhongTrong.DataSource = dt;
            cboPhongTrong.DisplayMember = "HienThi";
            cboPhongTrong.ValueMember = "MaPhong";
        }
        private void LoadDanhSachPhieuDat()
        {
            string sql = @"SELECT pd.MaPhieuDat, kh.HoTen, pd.MaPhong, pd.NgayDat, 
                                  pd.NgayDen, pd.NgayDiDuKien, pd.TienCoc, pd.TrangThai, pd.GhiChu
                           FROM PHIEUDAT pd
                           JOIN KHACHHANG kh ON pd.MaKH = kh.MaKH
                           ORDER BY pd.MaPhieuDat DESC";
            dgvPhieuDat.DataSource = DataProvider.ExecuteQuery(sql);

            // Đổi tên tiêu đề cột sang tiếng Việt có dấu
            dgvPhieuDat.Columns["MaPhieuDat"].HeaderText = "Mã phiếu đặt";
            dgvPhieuDat.Columns["HoTen"].HeaderText = "Khách hàng";
            dgvPhieuDat.Columns["MaPhong"].HeaderText = "Mã phòng";
            dgvPhieuDat.Columns["NgayDat"].HeaderText = "Ngày đặt";
            dgvPhieuDat.Columns["NgayDen"].HeaderText = "Ngày đến";
            dgvPhieuDat.Columns["NgayDiDuKien"].HeaderText = "Ngày đi dự kiến";
            dgvPhieuDat.Columns["TienCoc"].HeaderText = "Tiền cọc";
            dgvPhieuDat.Columns["TrangThai"].HeaderText = "Trạng thái";
            dgvPhieuDat.Columns["GhiChu"].HeaderText = "Ghi chú";

            // Định dạng số tiền cọc có dấu phẩy (ví dụ: 200,000)
            dgvPhieuDat.Columns["TienCoc"].DefaultCellStyle.Format = "N0";
        }

        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue == null || cboPhongTrong.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng và phòng trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra ràng buộc CK_PHIEUDAT_NGAY (NgayDiDuKien > NgayDen) trong SQL
            if (dtpNgayDi.Value.Date <= dtpNgayDen.Value.Date)
            {
                MessageBox.Show("Ngày đi dự kiến phải lớn hơn ngày đến ít nhất 1 ngày!", "Sai ngày", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtTienCoc.Text.Trim(), out decimal tienCoc) || tienCoc < 0)
            {
                MessageBox.Show("Tiền cọc phải là số lớn hơn hoặc bằng 0!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maKH = Convert.ToInt32(cboKhachHang.SelectedValue);
            string maPhong = cboPhongTrong.SelectedValue.ToString();

            using (SqlConnection conn = DataProvider.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // 1. Thêm vào bảng PHIEUDAT
                    string sqlInsert = @"INSERT INTO PHIEUDAT (MaKH, MaPhong, NgayDen, NgayDiDuKien, TienCoc, TrangThai, GhiChu)
                                         VALUES (@MaKH, @MaPhong, @NgayDen, @NgayDiDuKien, @TienCoc, 'DaDat', @GhiChu)";
                    using (SqlCommand cmd1 = new SqlCommand(sqlInsert, conn, tran))
                    {
                        cmd1.Parameters.AddWithValue("@MaKH", maKH);
                        cmd1.Parameters.AddWithValue("@MaPhong", maPhong);
                        cmd1.Parameters.AddWithValue("@NgayDen", dtpNgayDen.Value.Date);
                        cmd1.Parameters.AddWithValue("@NgayDiDuKien", dtpNgayDi.Value.Date);
                        cmd1.Parameters.AddWithValue("@TienCoc", tienCoc);
                        cmd1.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text.Trim());
                        cmd1.ExecuteNonQuery();
                    }

                    // 2. Cập nhật tình trạng phòng thành 'DaDat'
                    string sqlUpdatePhong = "UPDATE PHONG SET TinhTrang = 'DaDat' WHERE MaPhong = @MaPhong";
                    using (SqlCommand cmd2 = new SqlCommand(sqlUpdatePhong, conn, tran))
                    {
                        cmd2.Parameters.AddWithValue("@MaPhong", maPhong);
                        cmd2.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("Đặt phòng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtTienCoc.Text = "0";
                    txtGhiChu.Clear();
                    LoadComboBoxPhongTrong();
                    LoadDanhSachPhieuDat();
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Lỗi khi đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuyDat_Click(object sender, EventArgs e)
        {
            if (dgvPhieuDat.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn phiếu đặt cần hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string trangThai = dgvPhieuDat.CurrentRow.Cells["TrangThai"].Value.ToString();
            if (trangThai != "DaDat")
            {
                MessageBox.Show("Chỉ có thể hủy phiếu đang ở trạng thái 'DaDat'!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maPhieuDat = Convert.ToInt32(dgvPhieuDat.CurrentRow.Cells["MaPhieuDat"].Value);
            string maPhong = dgvPhieuDat.CurrentRow.Cells["MaPhong"].Value.ToString();

            if (MessageBox.Show($"Bạn có chắc muốn hủy phiếu đặt #{maPhieuDat}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using (SqlConnection conn = DataProvider.GetConnection())
                {
                    conn.Open();
                    SqlTransaction tran = conn.BeginTransaction();
                    try
                    {
                        // 1. Đổi trạng thái phiếu đặt thành 'Huy'
                        string sqlHuy = "UPDATE PHIEUDAT SET TrangThai = 'Huy' WHERE MaPhieuDat = @MaPhieuDat";
                        using (SqlCommand cmd1 = new SqlCommand(sqlHuy, conn, tran))
                        {
                            cmd1.Parameters.AddWithValue("@MaPhieuDat", maPhieuDat);
                            cmd1.ExecuteNonQuery();
                        }

                        // 2. Trả lại phòng về 'Trong'
                        string sqlPhong = "UPDATE PHONG SET TinhTrang = 'Trong' WHERE MaPhong = @MaPhong";
                        using (SqlCommand cmd2 = new SqlCommand(sqlPhong, conn, tran))
                        {
                            cmd2.Parameters.AddWithValue("@MaPhong", maPhong);
                            cmd2.ExecuteNonQuery();
                        }

                        tran.Commit();
                        MessageBox.Show("Đã hủy phiếu đặt phòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadComboBoxPhongTrong();
                        LoadDanhSachPhieuDat();
                    }
                    catch (Exception ex)
                    {
                        tran.Rollback();
                        MessageBox.Show("Lỗi khi hủy đặt phòng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTienCoc.Text = "0";
            txtGhiChu.Clear();
            LoadComboBoxKhachHang();
            LoadComboBoxPhongTrong();
            LoadDanhSachPhieuDat();
        }
    }
}
