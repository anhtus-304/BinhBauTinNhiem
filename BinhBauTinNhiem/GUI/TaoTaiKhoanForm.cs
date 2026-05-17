using System;
using System.Windows.Forms;
using BinhBauTinNhiem.BUS;

namespace BinhBauTinNhiem.GUI
{
    public partial class TaoTaiKhoanForm : Form
    {
        private UserBUS userBUS = new UserBUS();

        public TaoTaiKhoanForm()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string salt = txtSalt.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username và Password không được để trống.");
                return;
            }

            int role = cboRole.SelectedIndex + 1;
            int? nvID = nudNhanVienID.Value > 0 ? (int?)nudNhanVienID.Value : null;
            int? dvID = nudDonVi.Value > 0 ? (int?)nudDonVi.Value : null;

            userBUS.TaoTaiKhoan(username, password, salt, role, nvID, dvID, out string ketQua);
            MessageBox.Show(ketQua);
            if (ketQua == "THANH_CONG")
                this.Close();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}