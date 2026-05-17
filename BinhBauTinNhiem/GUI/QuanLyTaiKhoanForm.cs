using System;
using System.Windows.Forms;
using BinhBauTinNhiem.BUS;

namespace BinhBauTinNhiem.GUI
{
    public partial class QuanLyTaiKhoanForm : Form
    {
        private UserBUS userBUS = new UserBUS();

        public QuanLyTaiKhoanForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = userBUS.GetUsers();
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            new TaoTaiKhoanForm().ShowDialog();
            LoadUsers();
        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
            userBUS.KhoaTaiKhoan(id, out string kq);
            MessageBox.Show(kq);
            LoadUsers();
        }

        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
            userBUS.MoKhoaTaiKhoan(id, out string kq);
            MessageBox.Show(kq);
            LoadUsers();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
            string roleStr = Microsoft.VisualBasic.Interaction.InputBox("Nhập RoleID mới (1-5):", "Sửa");
            if (!string.IsNullOrEmpty(roleStr) && int.TryParse(roleStr, out int role))
            {
                userBUS.SuaUser(id, role, null, null, out string kq);
                MessageBox.Show(kq);
                LoadUsers();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
            if (MessageBox.Show("Xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                userBUS.XoaUser(id, out string kq);
                MessageBox.Show(kq);
                LoadUsers();
            }
        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
            string newPass = Microsoft.VisualBasic.Interaction.InputBox("Nhập mật khẩu mới:", "Đổi mật khẩu");
            if (!string.IsNullOrEmpty(newPass))
            {
                userBUS.DoiMatKhau(id, newPass, "SALT_DEFAULT", out string kq);
                MessageBox.Show(kq);
            }
        }
    }
}