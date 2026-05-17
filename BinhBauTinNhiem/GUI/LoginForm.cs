using System;
using System.Windows.Forms;
using BinhBauTinNhiem.DAO;

namespace BinhBauTinNhiem.GUI
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string passwordHash = UserDAO.ComputeSHA256(password);
            MessageBox.Show("Hash vừa băm: " + passwordHash);
            var userDAO = new UserDAO();
            if (userDAO.DangNhap(username, passwordHash, out int uid, out int rid, out int? nvid, out int? dvid, out string msg))
            {
                BUS.UserSession.UserID = uid;
                BUS.UserSession.Username = username;
                BUS.UserSession.RoleID = rid;
                BUS.UserSession.NhanVienID = nvid;
                BUS.UserSession.DonViPhuTrachID = dvid;
                this.Hide();
                new MainForm().ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show(msg, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}