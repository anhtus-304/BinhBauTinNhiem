namespace BinhBauTinNhiem.GUI
{
    partial class TaoTaiKhoanForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtSalt;
        private System.Windows.Forms.ComboBox cboRole;
        private System.Windows.Forms.NumericUpDown nudNhanVienID;
        private System.Windows.Forms.NumericUpDown nudDonVi;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuy;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblSalt;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblNhanVienID;
        private System.Windows.Forms.Label lblDonVi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtSalt = new System.Windows.Forms.TextBox();
            this.cboRole = new System.Windows.Forms.ComboBox();
            this.nudNhanVienID = new System.Windows.Forms.NumericUpDown();
            this.nudDonVi = new System.Windows.Forms.NumericUpDown();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnHuy = new System.Windows.Forms.Button();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblSalt = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblNhanVienID = new System.Windows.Forms.Label();
            this.lblDonVi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudNhanVienID)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonVi)).BeginInit();
            this.SuspendLayout();
            // 
            // txtUsername
            // 
            this.txtUsername.Location = new System.Drawing.Point(120, 20);
            this.txtUsername.Size = new System.Drawing.Size(220, 23);
            // 
            // txtPassword
            // 
            this.txtPassword.Location = new System.Drawing.Point(120, 55);
            this.txtPassword.Size = new System.Drawing.Size(220, 23);
            this.txtPassword.PasswordChar = '*';
            // 
            // txtSalt
            // 
            this.txtSalt.Location = new System.Drawing.Point(120, 90);
            this.txtSalt.Size = new System.Drawing.Size(220, 23);
            this.txtSalt.Text = "SALT_DEFAULT";
            // 
            // cboRole
            // 
            this.cboRole.Location = new System.Drawing.Point(120, 125);
            this.cboRole.Size = new System.Drawing.Size(220, 23);
            this.cboRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRole.Items.AddRange(new object[] {
                "1 - Ban Tổ Chức",
                "2 - Tổ Lập Danh Sách",
                "3 - Người Đi Bầu",
                "4 - Tổ Theo Dõi",
                "5 - Tổ Giám Sát"});
            this.cboRole.SelectedIndex = 0;
            // 
            // nudNhanVienID
            // 
            this.nudNhanVienID.Location = new System.Drawing.Point(120, 160);
            this.nudNhanVienID.Size = new System.Drawing.Size(100, 23);
            this.nudNhanVienID.Minimum = 0;
            this.nudNhanVienID.Maximum = 1000;
            // 
            // nudDonVi
            // 
            this.nudDonVi.Location = new System.Drawing.Point(120, 195);
            this.nudDonVi.Size = new System.Drawing.Size(100, 23);
            this.nudDonVi.Minimum = 0;
            this.nudDonVi.Maximum = 100;
            // 
            // btnLuu
            // 
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Location = new System.Drawing.Point(120, 235);
            this.btnLuu.Size = new System.Drawing.Size(80, 30);
            this.btnLuu.BackColor = System.Drawing.Color.ForestGreen;
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            // 
            // btnHuy
            // 
            this.btnHuy.Text = "Hủy";
            this.btnHuy.Location = new System.Drawing.Point(220, 235);
            this.btnHuy.Size = new System.Drawing.Size(80, 30);
            this.btnHuy.BackColor = System.Drawing.Color.Gray;
            this.btnHuy.ForeColor = System.Drawing.Color.White;
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Location = new System.Drawing.Point(20, 23);
            this.lblUsername.Text = "Username:";
            // 
            // lblPassword
            // 
            this.lblPassword.AutoSize = true;
            this.lblPassword.Location = new System.Drawing.Point(20, 58);
            this.lblPassword.Text = "Password:";
            // 
            // lblSalt
            // 
            this.lblSalt.AutoSize = true;
            this.lblSalt.Location = new System.Drawing.Point(20, 93);
            this.lblSalt.Text = "Salt:";
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Location = new System.Drawing.Point(20, 128);
            this.lblRole.Text = "Role:";
            // 
            // lblNhanVienID
            // 
            this.lblNhanVienID.AutoSize = true;
            this.lblNhanVienID.Location = new System.Drawing.Point(20, 163);
            this.lblNhanVienID.Text = "Nhân viên ID:";
            // 
            // lblDonVi
            // 
            this.lblDonVi.AutoSize = true;
            this.lblDonVi.Location = new System.Drawing.Point(20, 198);
            this.lblDonVi.Text = "Đơn vị phụ trách:";
            // 
            // TaoTaiKhoanForm
            // 
            this.ClientSize = new System.Drawing.Size(400, 300);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblSalt);
            this.Controls.Add(this.txtSalt);
            this.Controls.Add(this.lblRole);
            this.Controls.Add(this.cboRole);
            this.Controls.Add(this.lblNhanVienID);
            this.Controls.Add(this.nudNhanVienID);
            this.Controls.Add(this.lblDonVi);
            this.Controls.Add(this.nudDonVi);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnHuy);
            this.Text = "Tạo tài khoản mới";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            ((System.ComponentModel.ISupportInitialize)(this.nudNhanVienID)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDonVi)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}