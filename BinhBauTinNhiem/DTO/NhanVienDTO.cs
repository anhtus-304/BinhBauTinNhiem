using System;
namespace BinhBauTinNhiem.DTO
{
    public class NhanVienDTO
    {
        public int NhanVienID { get; set; }
        public string MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public string Phai { get; set; }
        public DateTime NgaySinh { get; set; }
        public string QueQuan { get; set; }
        public string QuocTich { get; set; }
        public string DiaChiThuongTru { get; set; }
        public string DiaChiTamTru { get; set; }
        public int DonViID { get; set; }
        public string TenDonVi { get; set; }
        public string TenChucVu { get; set; }
        public string TrangThaiHienThi { get; set; }
    }
}