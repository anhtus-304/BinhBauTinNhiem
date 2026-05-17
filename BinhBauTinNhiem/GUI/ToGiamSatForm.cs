using System;
using System.Windows.Forms;
using BinhBauTinNhiem.BUS;

namespace BinhBauTinNhiem.GUI
{
    public partial class ToGiamSatForm : Form
    {
        public ToGiamSatForm()
        {
            InitializeComponent();
            LoadAll();
        }

        private void LoadAll()
        {
            try
            {
                dgvNV.DataSource = new NhanVienBUS().GetEmployeeList();
                dgvUV.DataSource = new UngVienBUS().GetUngVienDotHienTai();
                PhieuBauBUS pBUS = new PhieuBauBUS();
                dgvPhieu.DataSource = pBUS.ThongKePhieu();
                dgvTienDo.DataSource = pBUS.TienDoBoPhieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}