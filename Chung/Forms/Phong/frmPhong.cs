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
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupThongTin_Enter(object sender, EventArgs e)
        {

        }

        private void nudTang_ValueChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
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

        private void lblDanhSach_Enter(object sender, EventArgs e)
        {

        }

        private void lblGia_Click(object sender, EventArgs e)
        {

        }

        private void lblGhiChu_Click(object sender, EventArgs e)
        {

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
    }
}
