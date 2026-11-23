using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using Chung.Helpers;

namespace Chung.Forms
{
    public partial class frmTraPhong : Form
    {
        decimal donGiaPhong = 0;
        decimal tienPhong = 0;
        decimal tienDV = 0;
        decimal tienCoc = 0;
        decimal tongThanhToan = 0;
        int soDem = 1;

        public frmTraPhong()
        {
            InitializeComponent();
        }

        private void frmTraPhong_Load(object sender, EventArgs e)
        {
            LoadPhieu();
            TinhTien();
            LoadHoaDon();
        }

        // Danh sách phòng đang có khách (chưa trả)
        void LoadPhieu()
        {
            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT pn.MaPhieuNhan, ph.TenPhong + N' - ' + kh.HoTen AS Hien " +
                "FROM PHIEUNHAN pn " +
                "JOIN PHONG ph ON ph.MaPhong = pn.MaPhong " +
                "JOIN KHACHHANG kh ON kh.MaKH = pn.MaKH " +
                "WHERE pn.TrangThai = 'DangO' " +
                "ORDER BY ph.MaPhong");

            cboPhieu.DisplayMember = "Hien";
            cboPhieu.ValueMember = "MaPhieuNhan";
            cboPhieu.DataSource = dt;
        }

        // Tính tiền cho phiếu đang chọn
        void TinhTien()
        {
            if (cboPhieu.SelectedValue == null)
            {
                txtKhach.Clear(); txtSoNgay.Clear(); txtDonGiaPhong.Clear();
                txtTienPhong.Clear(); txtTienDV.Clear(); txtTienCoc.Clear(); txtTong.Clear();
                btnThanhToan.Enabled = false;
                return;
            }
            btnThanhToan.Enabled = true;

            // Khách, ngày nhận, đơn giá phòng, tiền cọc (nếu nhận từ phiếu đặt)
            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT kh.HoTen, pn.NgayNhan, lp.DonGia, ISNULL(pd.TienCoc, 0) AS TienCoc " +
                "FROM PHIEUNHAN pn " +
                "JOIN KHACHHANG kh ON kh.MaKH = pn.MaKH " +
                "JOIN PHONG ph ON ph.MaPhong = pn.MaPhong " +
                "JOIN LOAI_PHONG lp ON lp.MaLoaiPhong = ph.MaLoaiPhong " +
                "LEFT JOIN PHIEUDAT pd ON pd.MaPhieuDat = pn.MaPhieuDat " +
                "WHERE pn.MaPhieuNhan = @p",
                new SqlParameter("@p", cboPhieu.SelectedValue));

            if (dt.Rows.Count == 0) return;

            DataRow r = dt.Rows[0];
            txtKhach.Text = r["HoTen"].ToString();
            dtpNgayDen.Value = Convert.ToDateTime(r["NgayNhan"]);
            donGiaPhong = Convert.ToDecimal(r["DonGia"]);
            tienCoc = Convert.ToDecimal(r["TienCoc"]);

            // Tổng tiền dịch vụ đã dùng
            DataTable dtDV = DataProvider.ExecuteQuery(
                "SELECT ISNULL(SUM(DonGia * SoLuong), 0) AS Tong " +
                "FROM SUDUNGDICHVU WHERE MaPhieuNhan = @p",
                new SqlParameter("@p", cboPhieu.SelectedValue));
            tienDV = Convert.ToDecimal(dtDV.Rows[0]["Tong"]);

            // Số đêm (ở trong ngày vẫn tính tối thiểu 1 đêm)
            soDem = (dtpNgayDi.Value.Date - dtpNgayDen.Value.Date).Days;
            if (soDem < 1) soDem = 1;

            tienPhong = soDem * donGiaPhong;
            tongThanhToan = tienPhong + tienDV - tienCoc;
            if (tongThanhToan < 0) tongThanhToan = 0;

            txtSoNgay.Text = soDem.ToString();
            txtDonGiaPhong.Text = donGiaPhong.ToString("N0");
            txtTienPhong.Text = tienPhong.ToString("N0");
            txtTienDV.Text = tienDV.ToString("N0");
            txtTienCoc.Text = tienCoc.ToString("N0");
            txtTong.Text = tongThanhToan.ToString("N0");
        }

        void LoadHoaDon()
        {
            DataTable dt = DataProvider.ExecuteQuery(
                "SELECT h.MaHoaDon, kh.HoTen, ph.TenPhong, h.NgayLap, h.SoDem, " +
                "       h.TienPhong, h.TienDichVu, h.TienCoc, h.TongTien, h.NguoiLap " +
                "FROM HOADON h " +
                "JOIN PHIEUNHAN pn ON pn.MaPhieuNhan = h.MaPhieuNhan " +
                "JOIN KHACHHANG kh ON kh.MaKH = pn.MaKH " +
                "JOIN PHONG ph ON ph.MaPhong = pn.MaPhong " +
                "ORDER BY h.NgayLap DESC");

            dgvHoaDon.DataSource = dt;

            dgvHoaDon.Columns["MaHoaDon"].HeaderText = "Mã HĐ";
            dgvHoaDon.Columns["HoTen"].HeaderText = "Khách hàng";
            dgvHoaDon.Columns["TenPhong"].HeaderText = "Phòng";
            dgvHoaDon.Columns["NgayLap"].HeaderText = "Ngày lập";
            dgvHoaDon.Columns["SoDem"].HeaderText = "Số đêm";
            dgvHoaDon.Columns["TienPhong"].HeaderText = "Tiền phòng";
            dgvHoaDon.Columns["TienDichVu"].HeaderText = "Tiền dịch vụ";
            dgvHoaDon.Columns["TienCoc"].HeaderText = "Tiền cọc";
            dgvHoaDon.Columns["TongTien"].HeaderText = "Tổng tiền";
            dgvHoaDon.Columns["NguoiLap"].HeaderText = "Người lập";

            dgvHoaDon.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            dgvHoaDon.Columns["TienPhong"].DefaultCellStyle.Format = "N0";
            dgvHoaDon.Columns["TienDichVu"].DefaultCellStyle.Format = "N0";
            dgvHoaDon.Columns["TienCoc"].DefaultCellStyle.Format = "N0";
            dgvHoaDon.Columns["TongTien"].DefaultCellStyle.Format = "N0";
        }

        private void cboPhieu_SelectionChangeCommitted(object sender, EventArgs e)
        {
            TinhTien();
        }

        private void dtpNgayDi_ValueChanged(object sender, EventArgs e)
        {
            TinhTien();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (cboPhieu.SelectedValue == null) return;

            if (dtpNgayDi.Value.Date < dtpNgayDen.Value.Date)
            {
                MessageBox.Show("Ngày trả không được trước ngày nhận phòng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Xác nhận thanh toán " + txtTong.Text + " VNĐ và trả phòng?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            // Cả 3 thao tác nằm trong 1 transaction: lỗi thì hoàn tác toàn bộ
            string sql =
                "SET XACT_ABORT ON; " +
                "BEGIN TRY " +
                "  BEGIN TRAN; " +
                "  INSERT INTO HOADON(MaPhieuNhan, NgayLap, SoDem, TienPhong, TienDichVu, TienCoc, TongTien, NguoiLap) " +
                "  VALUES(@p, GETDATE(), @sodem, @tp, @tdv, @coc, @tong, @nguoi); " +
                "  UPDATE PHIEUNHAN SET TrangThai = 'DaTra', NgayTraThucTe = @ngaytra WHERE MaPhieuNhan = @p; " +
                "  UPDATE PHONG SET TinhTrang = 'DangDon' " +
                "  WHERE MaPhong = (SELECT MaPhong FROM PHIEUNHAN WHERE MaPhieuNhan = @p); " +
                "  COMMIT; " +
                "END TRY " +
                "BEGIN CATCH " +
                "  IF @@TRANCOUNT > 0 ROLLBACK; " +
                "  THROW; " +
                "END CATCH; " +
                "SELECT 1 AS OK;";

            try
            {
                DataProvider.ExecuteQuery(sql,
                    new SqlParameter("@p", cboPhieu.SelectedValue),
                    new SqlParameter("@sodem", soDem),
                    new SqlParameter("@tp", tienPhong),
                    new SqlParameter("@tdv", tienDV),
                    new SqlParameter("@coc", tienCoc),
                    new SqlParameter("@tong", tongThanhToan),
                    new SqlParameter("@nguoi", (object)PhienDangNhap.TenDangNhap ?? DBNull.Value),
                    new SqlParameter("@ngaytra", dtpNgayDi.Value));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thanh toán: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Thanh toán và trả phòng thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadPhieu();
            TinhTien();
            LoadHoaDon();
        }
    }
}