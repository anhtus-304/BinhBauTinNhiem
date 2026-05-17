using System;
using System.Windows.Forms;
using BinhBauTinNhiem.BUS;

namespace BinhBauTinNhiem.GUI
{
    public partial class ToTheoDoiForm : Form
    {
        private PhieuBauBUS bus = new PhieuBauBUS();

        public ToTheoDoiForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dgvTienDo.DataSource = bus.TienDoBoPhieu();
                dgvThongKe.DataSource = bus.ThongKePhieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}