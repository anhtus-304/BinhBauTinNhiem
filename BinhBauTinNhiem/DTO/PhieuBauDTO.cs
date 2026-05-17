namespace BinhBauTinNhiem.DTO
{
    public class ThongKeUngVienDTO
    {
        public int UngVienID { get; set; }
        public string TenUngVien { get; set; }
        public int TongSoPhieu { get; set; }
    }

    public class TienDoCuTriDTO
    {
        public int NhanVienID { get; set; }
        public string TenCuTri { get; set; }
        public string MaNhanVien { get; set; }
        public string TenDonVi { get; set; }
        public string TrangThaiBauCu { get; set; }
    }
}