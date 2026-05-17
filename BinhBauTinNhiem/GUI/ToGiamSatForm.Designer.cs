namespace BinhBauTinNhiem.GUI
{
    partial class ToGiamSatForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabNV;
        private System.Windows.Forms.TabPage tabUV;
        private System.Windows.Forms.TabPage tabPhieu;
        private System.Windows.Forms.TabPage tabTienDo;
        private System.Windows.Forms.DataGridView dgvNV;
        private System.Windows.Forms.DataGridView dgvUV;
        private System.Windows.Forms.DataGridView dgvPhieu;
        private System.Windows.Forms.DataGridView dgvTienDo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabNV = new System.Windows.Forms.TabPage();
            this.dgvNV = new System.Windows.Forms.DataGridView();
            this.tabUV = new System.Windows.Forms.TabPage();
            this.dgvUV = new System.Windows.Forms.DataGridView();
            this.tabPhieu = new System.Windows.Forms.TabPage();
            this.dgvPhieu = new System.Windows.Forms.DataGridView();
            this.tabTienDo = new System.Windows.Forms.TabPage();
            this.dgvTienDo = new System.Windows.Forms.DataGridView();
            this.tabControl.SuspendLayout();
            this.tabNV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNV)).BeginInit();
            this.tabUV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUV)).BeginInit();
            this.tabPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).BeginInit();
            this.tabTienDo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTienDo)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabNV);
            this.tabControl.Controls.Add(this.tabUV);
            this.tabControl.Controls.Add(this.tabPhieu);
            this.tabControl.Controls.Add(this.tabTienDo);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Arial", 10F);
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1100, 650);
            this.tabControl.TabIndex = 0;
            // 
            // tabNV
            // 
            this.tabNV.Controls.Add(this.dgvNV);
            this.tabNV.Location = new System.Drawing.Point(4, 25);
            this.tabNV.Name = "tabNV";
            this.tabNV.Size = new System.Drawing.Size(1092, 621);
            this.tabNV.TabIndex = 0;
            this.tabNV.Text = "Nhân viên";
            // 
            // dgvNV
            // 
            this.dgvNV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvNV.Location = new System.Drawing.Point(0, 0);
            this.dgvNV.Name = "dgvNV";
            this.dgvNV.ReadOnly = true;
            this.dgvNV.Size = new System.Drawing.Size(1092, 621);
            this.dgvNV.TabIndex = 0;
            // 
            // tabUV
            // 
            this.tabUV.Controls.Add(this.dgvUV);
            this.tabUV.Location = new System.Drawing.Point(4, 25);
            this.tabUV.Name = "tabUV";
            this.tabUV.Size = new System.Drawing.Size(1092, 621);
            this.tabUV.TabIndex = 1;
            this.tabUV.Text = "Ứng viên";
            // 
            // dgvUV
            // 
            this.dgvUV.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUV.Location = new System.Drawing.Point(0, 0);
            this.dgvUV.Name = "dgvUV";
            this.dgvUV.ReadOnly = true;
            this.dgvUV.Size = new System.Drawing.Size(1092, 621);
            this.dgvUV.TabIndex = 0;
            // 
            // tabPhieu
            // 
            this.tabPhieu.Controls.Add(this.dgvPhieu);
            this.tabPhieu.Location = new System.Drawing.Point(4, 25);
            this.tabPhieu.Name = "tabPhieu";
            this.tabPhieu.Size = new System.Drawing.Size(192, 71);
            this.tabPhieu.TabIndex = 2;
            this.tabPhieu.Text = "Thống kê phiếu";
            // 
            // dgvPhieu
            // 
            this.dgvPhieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhieu.Location = new System.Drawing.Point(0, 0);
            this.dgvPhieu.Name = "dgvPhieu";
            this.dgvPhieu.ReadOnly = true;
            this.dgvPhieu.Size = new System.Drawing.Size(192, 71);
            this.dgvPhieu.TabIndex = 0;
            // 
            // tabTienDo
            // 
            this.tabTienDo.Controls.Add(this.dgvTienDo);
            this.tabTienDo.Location = new System.Drawing.Point(4, 25);
            this.tabTienDo.Name = "tabTienDo";
            this.tabTienDo.Size = new System.Drawing.Size(1092, 621);
            this.tabTienDo.TabIndex = 3;
            this.tabTienDo.Text = "Tiến độ";
            // 
            // dgvTienDo
            // 
            this.dgvTienDo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTienDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTienDo.Location = new System.Drawing.Point(0, 0);
            this.dgvTienDo.Name = "dgvTienDo";
            this.dgvTienDo.ReadOnly = true;
            this.dgvTienDo.Size = new System.Drawing.Size(1092, 621);
            this.dgvTienDo.TabIndex = 0;
            // 
            // ToGiamSatForm
            // 
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.Controls.Add(this.tabControl);
            this.Name = "ToGiamSatForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GIÁM SÁT HỆ THỐNG";
            this.tabControl.ResumeLayout(false);
            this.tabNV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNV)).EndInit();
            this.tabUV.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUV)).EndInit();
            this.tabPhieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).EndInit();
            this.tabTienDo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTienDo)).EndInit();
            this.ResumeLayout(false);

        }
    }
}