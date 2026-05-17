namespace BinhBauTinNhiem.GUI
{
    partial class ToLapDanhSachForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.Button btnXacNhan;
        private System.Windows.Forms.Label lblDonVi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.btnXacNhan = new System.Windows.Forms.Button();
            this.lblDonVi = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.Location = new System.Drawing.Point(20, 60);
            this.dgvNhanVien.Size = new System.Drawing.Size(740, 350);
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // btnXacNhan
            // 
            this.btnXacNhan.Text = "XÁC NHẬN DANH SÁCH";
            this.btnXacNhan.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.btnXacNhan.BackColor = System.Drawing.Color.ForestGreen;
            this.btnXacNhan.ForeColor = System.Drawing.Color.White;
            this.btnXacNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXacNhan.Location = new System.Drawing.Point(280, 430);
            this.btnXacNhan.Size = new System.Drawing.Size(220, 40);
            this.btnXacNhan.Click += new System.EventHandler(this.btnXacNhan_Click);
            // 
            // lblDonVi
            // 
            this.lblDonVi.AutoSize = true;
            this.lblDonVi.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblDonVi.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblDonVi.Location = new System.Drawing.Point(20, 20);
            this.lblDonVi.Text = "Đơn vị phụ trách: ";
            // 
            // ToLapDanhSachForm
            // 
            this.ClientSize = new System.Drawing.Size(800, 520);
            this.Controls.Add(this.lblDonVi);
            this.Controls.Add(this.dgvNhanVien);
            this.Controls.Add(this.btnXacNhan);
            this.Text = "LẬP DANH SÁCH CỬ TRI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}