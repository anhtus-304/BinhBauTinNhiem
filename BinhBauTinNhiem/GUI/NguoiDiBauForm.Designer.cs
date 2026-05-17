namespace BinhBauTinNhiem.GUI
{
    partial class NguoiDiBauForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.FlowLayoutPanel panelCheckBoxes;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelCheckBoxes = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // panelCheckBoxes
            // 
            this.panelCheckBoxes.Location = new System.Drawing.Point(30, 70);
            this.panelCheckBoxes.Size = new System.Drawing.Size(480, 240);
            this.panelCheckBoxes.BackColor = System.Drawing.Color.AliceBlue;
            this.panelCheckBoxes.AutoScroll = true;
            this.panelCheckBoxes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Text = "GỬI PHIẾU BẦU";
            this.btnSubmit.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.BackColor = System.Drawing.Color.Crimson;
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Location = new System.Drawing.Point(170, 340);
            this.btnSubmit.Size = new System.Drawing.Size(180, 45);
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Text = "CHỌN ĐÚNG 3 ỨNG VIÊN";
            this.lblTitle.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.AutoSize = true;
            // 
            // NguoiDiBauForm
            // 
            this.ClientSize = new System.Drawing.Size(550, 450);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.panelCheckBoxes);
            this.Controls.Add(this.btnSubmit);
            this.Text = "BỎ PHIẾU TÍN NHIỆM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}