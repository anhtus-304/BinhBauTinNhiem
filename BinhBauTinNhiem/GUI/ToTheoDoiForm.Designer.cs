namespace BinhBauTinNhiem.GUI
{
    partial class ToTheoDoiForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTienDo;
        private System.Windows.Forms.DataGridView dgvThongKe;
        private System.Windows.Forms.Label lblTienDo;
        private System.Windows.Forms.Label lblThongKe;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvTienDo = new System.Windows.Forms.DataGridView();
            this.dgvThongKe = new System.Windows.Forms.DataGridView();
            this.lblTienDo = new System.Windows.Forms.Label();
            this.lblThongKe = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTienDo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTienDo
            // 
            this.dgvTienDo.Location = new System.Drawing.Point(20, 55);
            this.dgvTienDo.Size = new System.Drawing.Size(890, 230);
            this.dgvTienDo.ReadOnly = true;
            this.dgvTienDo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // dgvThongKe
            // 
            this.dgvThongKe.Location = new System.Drawing.Point(20, 350);
            this.dgvThongKe.Size = new System.Drawing.Size(890, 200);
            this.dgvThongKe.ReadOnly = true;
            this.dgvThongKe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            // 
            // lblTienDo
            // 
            this.lblTienDo.Text = "TIẾN ĐỘ BỎ PHIẾU";
            this.lblTienDo.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.lblTienDo.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTienDo.Location = new System.Drawing.Point(20, 20);
            this.lblTienDo.AutoSize = true;
            // 
            // lblThongKe
            // 
            this.lblThongKe.Text = "THỐNG KÊ SỐ PHIẾU (ẨN DANH)";
            this.lblThongKe.Font = new System.Drawing.Font("Arial", 13F, System.Drawing.FontStyle.Bold);
            this.lblThongKe.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblThongKe.Location = new System.Drawing.Point(20, 310);
            this.lblThongKe.AutoSize = true;
            // 
            // ToTheoDoiForm
            // 
            this.ClientSize = new System.Drawing.Size(950, 650);
            this.Controls.Add(this.lblTienDo);
            this.Controls.Add(this.dgvTienDo);
            this.Controls.Add(this.lblThongKe);
            this.Controls.Add(this.dgvThongKe);
            this.Text = "DASHBOARD THEO DÕI KẾT QUẢ";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            ((System.ComponentModel.ISupportInitialize)(this.dgvTienDo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThongKe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}