using System;
using System.Data;
using System.Windows.Forms;
using BinhBauTinNhiem.DAO;

namespace BinhBauTinNhiem.GUI
{
    public partial class ChonNhanVienForm : Form
    {
        public int SelectedNhanVienID { get; private set; }

        public ChonNhanVienForm()
        {
            InitializeComponent();
            LoadNhanVien();
        }

        private void LoadNhanVien()
        {
            int dotID = new DotBinhBauDAO().GetActiveDotID();
            if (dotID == -1)
            {
                MessageBox.Show("Không có đợt bình bầu đang diễn ra.");
                this.Close();
                return;
            }

            DataTable dt = new NhanVienDAO().LayNhanVienChuaLaUngVien(dotID);
            dgvNhanVien.DataSource = dt;
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                SelectedNhanVienID = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["NhanVienID"].Value);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một nhân viên.");
            }
        }
    }
}