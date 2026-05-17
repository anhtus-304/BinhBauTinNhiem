using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BinhBauTinNhiem.BUS;

namespace BinhBauTinNhiem.GUI
{
    public partial class BanToChucForm : Form
    {
        private UngVienBUS ungVienBUS = new UngVienBUS();
        private UserBUS userBUS = new UserBUS();

        public BanToChucForm()
        {
            InitializeComponent();
            this.Load += (s, e) => { LoadUngVien(); LoadUsers(); };
        }

        private void LoadUngVien()
        {
            dgvUngVien.DataSource = ungVienBUS.GetUngVienDotHienTai();
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = userBUS.GetUsers();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var popup = new ChonNhanVienForm();
            if (popup.ShowDialog() == DialogResult.OK)
            {
                string moTa = Microsoft.VisualBasic.Interaction.InputBox("Nhập mô tả ứng viên:", "Thêm ứng viên", "");
                ungVienBUS.ThemUngVien(popup.SelectedNhanVienID, moTa, out string kq);
                MessageBox.Show(kq);
                LoadUngVien();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvUngVien.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvUngVien.CurrentRow.Cells["UngVienID"].Value);
                if (MessageBox.Show("Xóa ứng viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ungVienBUS.XoaUngVien(id, out string kq);
                    MessageBox.Show(kq);
                    LoadUngVien();
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvUngVien.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvUngVien.CurrentRow.Cells["UngVienID"].Value);
                string currentMoTa = dgvUngVien.CurrentRow.Cells["MoTa"].Value?.ToString();
                string moTaMoi = Microsoft.VisualBasic.Interaction.InputBox("Sửa mô tả:", "Sửa ứng viên", currentMoTa);
                if (moTaMoi != null)
                {
                    ungVienBUS.SuaMoTa(id, moTaMoi, out string kq);
                    MessageBox.Show(kq);
                    LoadUngVien();
                }
            }
        }

        // Các nút quản lý tài khoản
        private void btnTaoUser_Click(object sender, EventArgs e)
        {
            new TaoTaiKhoanForm().ShowDialog();
            LoadUsers();
        }

        private void btnKhoa_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                userBUS.KhoaTaiKhoan(id, out string kq);
                MessageBox.Show(kq);
                LoadUsers();
            }
        }

        private void btnMoKhoa_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                userBUS.MoKhoaTaiKhoan(id, out string kq);
                MessageBox.Show(kq);
                LoadUsers();
            }
        }

        private void btnSuaUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                string roleStr = Microsoft.VisualBasic.Interaction.InputBox("Nhập RoleID mới (1-5):", "Sửa");
                if (!string.IsNullOrEmpty(roleStr) && int.TryParse(roleStr, out int role))
                {
                    userBUS.SuaUser(id, role, null, null, out string kq);
                    MessageBox.Show(kq);
                    LoadUsers();
                }
            }
        }

        private void btnXoaUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                if (MessageBox.Show("Xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    userBUS.XoaUser(id, out string kq);
                    MessageBox.Show(kq);
                    LoadUsers();
                }
            }
        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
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
}