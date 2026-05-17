using System;
using System.Windows.Forms;
using BinhBauTinNhiem.BUS;

namespace BinhBauTinNhiem.GUI
{
    public partial class ToLapDanhSachForm : Form
    {
        private DanhSachCuTriBUS bus = new DanhSachCuTriBUS();

        public ToLapDanhSachForm()
        {
            InitializeComponent();
            LoadDanhSach();
        }

        private void LoadDanhSach()
        {
            try
            {
                NhanVienBUS nvBUS = new NhanVienBUS();
                dgvNhanVien.DataSource = nvBUS.GetEmployeeList(); // View đã lọc theo đơn vị
                lblDonVi.Text = "Đơn vị phụ trách: " + (UserSession.DonViPhuTrachID?.ToString() ?? "Chưa gán");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                bus.XacNhan(out string kq);
                MessageBox.Show(kq);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}