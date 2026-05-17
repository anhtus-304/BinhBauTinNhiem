using BinhBauTinNhiem.BUS;
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace BinhBauTinNhiem.GUI
{
    public partial class AuditLogForm : Form
    {
        public AuditLogForm()
        {
            InitializeComponent();
            LoadLog();
        }

        private void LoadLog()
        {
            try
            {
                dgvLog.DataSource = new PhieuBauBUS().GetLogHeThong();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}