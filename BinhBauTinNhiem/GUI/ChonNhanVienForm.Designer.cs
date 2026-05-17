namespace BinhBauTinNhiem.GUI
{
    partial class ChonNhanVienForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvNhanVien;
        private System.Windows.Forms.Button btnChon;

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
            this.dgvNhanVien = new System.Windows.Forms.DataGridView();
            this.btnChon = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvNhanVien
            // 
            this.dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvNhanVien.Height = 300;
            this.dgvNhanVien.ReadOnly = true;
            this.dgvNhanVien.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNhanVien.Location = new System.Drawing.Point(0, 0);
            // 
            // btnChon
            // 
            this.btnChon.Text = "CHỌN";
            this.btnChon.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnChon.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnChon.ForeColor = System.Drawing.Color.White;
            this.btnChon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChon.Size = new System.Drawing.Size(100, 40);
            this.btnChon.Location = new System.Drawing.Point((this.ClientSize.Width - 100) / 2, this.ClientSize.Height - 70);
            this.btnChon.Click += new System.EventHandler(this.btnChon_Click);
            // 
            // ChonNhanVienForm
            // 
            this.ClientSize = new System.Drawing.Size(650, 400);
            this.Controls.Add(this.dgvNhanVien);
            this.Controls.Add(this.btnChon);
            this.Text = "CHỌN NHÂN VIÊN";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhanVien)).EndInit();
            this.ResumeLayout(false);
        }
    }
}