using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Chung.Helpers;

namespace Chung.Forms
{
    public partial class frmSuDungDichVu : Form
    {
        public frmSuDungDichVu()
        {
            InitializeComponent();
        }

        private void frmSuDungDichVu_Load(object sender, EventArgs e)
        {
            LoadPhong();
            LoadDichVu();
            LoadGrid();
        }

        // Danh sách phòng đang có khách ở (phiếu nhận trạng thái DangO)
        void LoadPhong()
        {
            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT pn.MaPhieuNhan, ph.TenPhong + N' - ' + kh.HoTen AS Hien " +
                "FROM PHIEUNHAN pn " +
                "JOIN PHONG ph ON ph.MaPhong = pn.MaPhong " +
                "JOIN KHACHHANG kh ON kh.MaKH = pn.MaKH " +
                "WHERE pn.TrangThai = 'DangO' " +
                "ORDER BY ph.MaPhong");

            cboPhong.DisplayMember = "Hien";
            cboPhong.ValueMember = "MaPhieuNhan";
            cboPhong.DataSource = dt;
        }

        void LoadDichVu()
        {
            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT MaDV, TenDV, DonGia FROM DICHVU ORDER BY TenDV");

            cboDichVu.DisplayMember = "TenDV";
            cboDichVu.ValueMember = "MaDV";
            cboDichVu.DataSource = dt;
            HienDonGia();
        }

        void HienDonGia()
        {
            DataRowView drv = cboDichVu.SelectedItem as DataRowView;
            lblDonGia.Text = (drv == null) ? "0" : Convert.ToDecimal(drv["DonGia"]).ToString("N0");
        }

        // Hiện các dịch vụ đã dùng của phòng đang chọn
        void LoadGrid()
        {
            if (cboPhong.SelectedValue == null)
            {
                dgvSuDung.DataSource = null;
                lblTong.Text = "0";
                return;
            }

            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT s.MaSD, d.TenDV, s.DonGia, s.SoLuong, " +
                "       s.DonGia * s.SoLuong AS ThanhTien, s.NgaySuDung " +
                "FROM SUDUNGDICHVU s JOIN DICHVU d ON d.MaDV = s.MaDV " +
                "WHERE s.MaPhieuNhan = @p " +
                "ORDER BY s.NgaySuDung DESC",
                new SqlParameter("@p", cboPhong.SelectedValue));

            dgvSuDung.DataSource = dt;

            object tong = dt.Compute("SUM(ThanhTien)", "");
            lblTong.Text = (tong == DBNull.Value ? 0m : Convert.ToDecimal(tong)).ToString("N0");

            dgvSuDung.Columns["MaSD"].Visible = false;
            dgvSuDung.Columns["TenDV"].HeaderText = "Dịch vụ";
            dgvSuDung.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvSuDung.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvSuDung.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvSuDung.Columns["NgaySuDung"].HeaderText = "Ngày sử dụng";
            dgvSuDung.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            dgvSuDung.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
            dgvSuDung.Columns["NgaySuDung"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        private void cboPhong_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void cboDichVu_SelectionChangeCommitted(object sender, EventArgs e)
        {
            HienDonGia();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboPhong.SelectedValue == null)
            {
                MessageBox.Show("Hiện chưa có phòng nào đang có khách để thêm dịch vụ!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cboDichVu.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // Lưu đơn giá tại thời điểm dùng (lấy từ bảng DICHVU)
                DataProvider.ExecuteQuery(
                    "INSERT INTO SUDUNGDICHVU(MaPhieuNhan, MaDV, SoLuong, DonGia, NgaySuDung) " +
                    "SELECT @p, MaDV, @sl, DonGia, @ngay FROM DICHVU WHERE MaDV = @dv; " +
                    "SELECT 1 AS OK;",
                    new SqlParameter("@p", cboPhong.SelectedValue),
                    new SqlParameter("@dv", cboDichVu.SelectedValue),
                    new SqlParameter("@sl", (int)nudSoLuong.Value),
                    new SqlParameter("@ngay", dtpNgaySD.Value));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm dịch vụ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            nudSoLuong.Value = 1;
            LoadGrid();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSuDung.CurrentRow == null)
            {
                MessageBox.Show("Hãy chọn dòng cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Xóa dịch vụ này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                DataProvider.ExecuteQuery(
                    "DELETE FROM SUDUNGDICHVU WHERE MaSD = @id; SELECT 1 AS OK;",
                    new SqlParameter("@id", dgvSuDung.CurrentRow.Cells["MaSD"].Value));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            LoadGrid();
        }
    }
}