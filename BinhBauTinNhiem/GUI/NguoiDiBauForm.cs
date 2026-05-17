using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BinhBauTinNhiem.BUS;

namespace BinhBauTinNhiem.GUI
{
    public partial class NguoiDiBauForm : Form
    {
        private PhieuBauBUS phieuBauBUS = new PhieuBauBUS();
        private List<CheckBox> checkBoxes = new List<CheckBox>();

        public NguoiDiBauForm()
        {
            InitializeComponent();
            LoadUngVien();
        }

        private void LoadUngVien()
        {
            UngVienBUS ungVienBUS = new UngVienBUS();
            DataTable ds = ungVienBUS.GetUngVienDotHienTai();
            if (ds.Rows.Count != 5)
            {
                MessageBox.Show("Danh sách ứng viên chưa đủ 5 người.");
                return;
            }

            panelCheckBoxes.Controls.Clear();
            checkBoxes.Clear();

            foreach (DataRow row in ds.Rows)
            {
                CheckBox cb = new CheckBox
                {
                    Text = row["TenUngVien"].ToString() + " - " + row["TenDonVi"],
                    Font = new Font("Arial", 11),
                    AutoSize = true,
                    Margin = new Padding(10),
                    Tag = row["UngVienID"]
                };
                cb.CheckedChanged += Cb_CheckedChanged;
                checkBoxes.Add(cb);
                panelCheckBoxes.Controls.Add(cb);
            }

            DataTable phieuCu = phieuBauBUS.LayPhieuCuaToi();
            if (phieuCu != null)
            {
                var ids = phieuCu.AsEnumerable().Select(r => r.Field<int>("UngVienID")).ToList();
                foreach (var cb in checkBoxes)
                    cb.Checked = ids.Contains((int)cb.Tag);
            }
        }

        private void Cb_CheckedChanged(object sender, EventArgs e)
        {
            int count = checkBoxes.Count(cb => cb.Checked);
            if (count >= 3)
            {
                foreach (var cb in checkBoxes)
                    if (!cb.Checked) cb.Enabled = false;
            }
            else
            {
                foreach (var cb in checkBoxes)
                    cb.Enabled = true;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var selected = checkBoxes.Where(cb => cb.Checked).Select(cb => (int)cb.Tag).ToArray();
            if (selected.Length != 3)
            {
                MessageBox.Show("Phải chọn đúng 3 ứng viên. Hiện tại bạn chọn " + selected.Length + ".");
                return;
            }

            phieuBauBUS.BoPhieu(selected, out string kq);
            MessageBox.Show(kq);
            if (kq == "THANH_CONG")
                this.Close();
        }
    }
}