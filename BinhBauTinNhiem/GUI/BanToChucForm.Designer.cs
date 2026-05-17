namespace BinhBauTinNhiem.GUI
{
    partial class BanToChucForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabUngVien;
        private System.Windows.Forms.TabPage tabTaiKhoan;
        private System.Windows.Forms.DataGridView dgvUngVien;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Button btnTaoUser;
        private System.Windows.Forms.Button btnKhoa;
        private System.Windows.Forms.Button btnMoKhoa;
        private System.Windows.Forms.Button btnSuaUser;
        private System.Windows.Forms.Button btnXoaUser;
        private System.Windows.Forms.Button btnDoiMK;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabUngVien = new System.Windows.Forms.TabPage();
            this.dgvUngVien = new System.Windows.Forms.DataGridView();
            this.btnThem = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.tabTaiKhoan = new System.Windows.Forms.TabPage();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.btnTaoUser = new System.Windows.Forms.Button();
            this.btnKhoa = new System.Windows.Forms.Button();
            this.btnMoKhoa = new System.Windows.Forms.Button();
            this.btnSuaUser = new System.Windows.Forms.Button();
            this.btnXoaUser = new System.Windows.Forms.Button();
            this.btnDoiMK = new System.Windows.Forms.Button();
            this.tabControl.SuspendLayout();
            this.tabUngVien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUngVien)).BeginInit();
            this.tabTaiKhoan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabUngVien);
            this.tabControl.Controls.Add(this.tabTaiKhoan);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Arial", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1167, 533);
            this.tabControl.TabIndex = 0;
            // 
            // tabUngVien
            // 
            this.tabUngVien.Controls.Add(this.dgvUngVien);
            this.tabUngVien.Controls.Add(this.btnThem);
            this.tabUngVien.Controls.Add(this.btnXoa);
            this.tabUngVien.Controls.Add(this.btnSua);
            this.tabUngVien.Location = new System.Drawing.Point(4, 25);
            this.tabUngVien.Name = "tabUngVien";
            this.tabUngVien.Size = new System.Drawing.Size(1159, 504);
            this.tabUngVien.TabIndex = 0;
            this.tabUngVien.Text = "Quản lý Ứng viên";
            // 
            // dgvUngVien
            // 
            this.dgvUngVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUngVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvUngVien.Location = new System.Drawing.Point(0, 0);
            this.dgvUngVien.Name = "dgvUngVien";
            this.dgvUngVien.ReadOnly = true;
            this.dgvUngVien.Size = new System.Drawing.Size(1159, 400);
            this.dgvUngVien.TabIndex = 0;
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.Color.ForestGreen;
            this.btnThem.ForeColor = System.Drawing.Color.White;
            this.btnThem.Location = new System.Drawing.Point(50, 430);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(120, 35);
            this.btnThem.TabIndex = 1;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.Crimson;
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(200, 430);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(120, 35);
            this.btnXoa.TabIndex = 2;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSua.ForeColor = System.Drawing.Color.White;
            this.btnSua.Location = new System.Drawing.Point(350, 430);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(120, 35);
            this.btnSua.TabIndex = 3;
            this.btnSua.Text = "Sửa mô tả";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // tabTaiKhoan
            // 
            this.tabTaiKhoan.Controls.Add(this.dgvUsers);
            this.tabTaiKhoan.Controls.Add(this.btnTaoUser);
            this.tabTaiKhoan.Controls.Add(this.btnKhoa);
            this.tabTaiKhoan.Controls.Add(this.btnMoKhoa);
            this.tabTaiKhoan.Controls.Add(this.btnSuaUser);
            this.tabTaiKhoan.Controls.Add(this.btnXoaUser);
            this.tabTaiKhoan.Controls.Add(this.btnDoiMK);
            this.tabTaiKhoan.Location = new System.Drawing.Point(4, 25);
            this.tabTaiKhoan.Name = "tabTaiKhoan";
            this.tabTaiKhoan.Size = new System.Drawing.Size(892, 571);
            this.tabTaiKhoan.TabIndex = 1;
            this.tabTaiKhoan.Text = "Quản lý Tài khoản";
            // 
            // dgvUsers
            // 
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvUsers.Location = new System.Drawing.Point(0, 0);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.Size = new System.Drawing.Size(892, 380);
            this.dgvUsers.TabIndex = 0;
            // 
            // btnTaoUser
            // 
            this.btnTaoUser.BackColor = System.Drawing.Color.ForestGreen;
            this.btnTaoUser.ForeColor = System.Drawing.Color.White;
            this.btnTaoUser.Location = new System.Drawing.Point(30, 410);
            this.btnTaoUser.Name = "btnTaoUser";
            this.btnTaoUser.Size = new System.Drawing.Size(80, 35);
            this.btnTaoUser.TabIndex = 1;
            this.btnTaoUser.Text = "Tạo mới";
            this.btnTaoUser.UseVisualStyleBackColor = false;
            this.btnTaoUser.Click += new System.EventHandler(this.btnTaoUser_Click);
            // 
            // btnKhoa
            // 
            this.btnKhoa.Location = new System.Drawing.Point(120, 410);
            this.btnKhoa.Name = "btnKhoa";
            this.btnKhoa.Size = new System.Drawing.Size(80, 35);
            this.btnKhoa.TabIndex = 2;
            this.btnKhoa.Text = "Khóa";
            this.btnKhoa.Click += new System.EventHandler(this.btnKhoa_Click);
            // 
            // btnMoKhoa
            // 
            this.btnMoKhoa.Location = new System.Drawing.Point(210, 410);
            this.btnMoKhoa.Name = "btnMoKhoa";
            this.btnMoKhoa.Size = new System.Drawing.Size(80, 35);
            this.btnMoKhoa.TabIndex = 3;
            this.btnMoKhoa.Text = "Mở khóa";
            this.btnMoKhoa.Click += new System.EventHandler(this.btnMoKhoa_Click);
            // 
            // btnSuaUser
            // 
            this.btnSuaUser.Location = new System.Drawing.Point(300, 410);
            this.btnSuaUser.Name = "btnSuaUser";
            this.btnSuaUser.Size = new System.Drawing.Size(80, 35);
            this.btnSuaUser.TabIndex = 4;
            this.btnSuaUser.Text = "Sửa";
            this.btnSuaUser.Click += new System.EventHandler(this.btnSuaUser_Click);
            // 
            // btnXoaUser
            // 
            this.btnXoaUser.Location = new System.Drawing.Point(390, 410);
            this.btnXoaUser.Name = "btnXoaUser";
            this.btnXoaUser.Size = new System.Drawing.Size(80, 35);
            this.btnXoaUser.TabIndex = 5;
            this.btnXoaUser.Text = "Xóa";
            this.btnXoaUser.Click += new System.EventHandler(this.btnXoaUser_Click);
            // 
            // btnDoiMK
            // 
            this.btnDoiMK.Location = new System.Drawing.Point(480, 410);
            this.btnDoiMK.Name = "btnDoiMK";
            this.btnDoiMK.Size = new System.Drawing.Size(80, 35);
            this.btnDoiMK.TabIndex = 6;
            this.btnDoiMK.Text = "Đổi MK";
            this.btnDoiMK.Click += new System.EventHandler(this.btnDoiMK_Click);
            // 
            // BanToChucForm
            // 
            this.ClientSize = new System.Drawing.Size(1167, 533);
            this.Controls.Add(this.tabControl);
            this.Name = "BanToChucForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "QUẢN LÝ BAN TỔ CHỨC";
            this.tabControl.ResumeLayout(false);
            this.tabUngVien.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUngVien)).EndInit();
            this.tabTaiKhoan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);

        }
    }
}