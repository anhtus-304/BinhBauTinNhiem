using System;
using System.Drawing;
using System.Windows.Forms;
using BinhBauTinNhiem.BUS;

namespace BinhBauTinNhiem.GUI
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            panelMenu.Controls.Clear();
            Label lblMenuTitle = new Label
            {
                Text = "CHỨC NĂNG",
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 20)
            };
            panelMenu.Controls.Add(lblMenuTitle);

            int y = 60;
            switch (UserSession.RoleID)
            {
                case 1: // Ban Tổ Chức
                    AddMenuButton("Quản lý Ứng viên & Tài khoản", y, () => new BanToChucForm().ShowDialog());
                    break;
                case 2: // Tổ Lập Danh Sách
                    AddMenuButton("Lập danh sách cử tri", y, () => new ToLapDanhSachForm().ShowDialog());
                    break;
                case 3: // Người Đi Bầu
                    AddMenuButton("Bỏ phiếu tín nhiệm", y, () => new NguoiDiBauForm().ShowDialog());
                    break;
                case 4: // Tổ Theo Dõi
                    AddMenuButton("Dashboard theo dõi", y, () => new ToTheoDoiForm().ShowDialog());
                    break;
                case 5: // Tổ Giám Sát
                    AddMenuButton("Xem dữ liệu", y, () => new ToGiamSatForm().ShowDialog());
                    y += 50;
                    AddMenuButton("Nhật ký hệ thống", y, () => new AuditLogForm().ShowDialog());
                    break;
                default:
                    MessageBox.Show("Không xác định được vai trò.");
                    break;
            }
        }

        private void AddMenuButton(string text, int y, Action clickAction)
        {
            Button btn = new Button
            {
                Text = text,
                Font = new Font("Arial", 10, FontStyle.Bold),
                BackColor = Color.RoyalBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 40),
                Location = new Point(20, y),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            btn.Click += (s, ev) => clickAction();
            panelMenu.Controls.Add(btn);
        }
    }
}