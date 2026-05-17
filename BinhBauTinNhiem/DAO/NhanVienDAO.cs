using System.Data;
using System.Data.SqlClient;

namespace BinhBauTinNhiem.DAO
{
    public class NhanVienDAO
    {
        // View an toàn (ẩn LyDoVangMat, NoiCongTacCuThe)
        public DataTable LayDanhSachNhanVienPublic()
            => DataProvider.ExecuteQuery("SELECT * FROM V_NHAN_VIEN_PUBLIC ORDER BY TenDonVi, HoTen");

        // Bảng đầy đủ (dành cho Ban TC, Giám sát)
        public DataTable LayDanhSachNhanVienFull()
        {
            string query = @"
                SELECT NV.*, DV.TenDonVi, CV.TenChucVu
                FROM NHAN_VIEN NV
                JOIN DON_VI DV ON NV.DonViID = DV.DonViID
                LEFT JOIN CHUC_VU CV ON NV.ChucVuID = CV.ChucVuID
                ORDER BY DV.TenDonVi, NV.HoTen";
            return DataProvider.ExecuteQuery(query);
        }

        // Nhân viên chưa là ứng viên của đợt hiện tại (Ban TC dùng để thêm ứng viên)
        public DataTable LayNhanVienChuaLaUngVien(int dotID)
        {
            string query = @"
                SELECT * FROM V_NHAN_VIEN_PUBLIC
                WHERE NhanVienID NOT IN (SELECT NhanVienID FROM UNG_VIEN WHERE DotID = @DotID)
                  AND TrangThaiHienThi = N'Đang công tác'";
            return DataProvider.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@DotID", dotID) });
        }

        // Nhân viên đủ điều kiện bầu của một đơn vị (Tổ lập danh sách)
        public DataTable LayNhanVienDuDieuKien(int donViPhuTrachID)
        {
            string query = @"
                SELECT * FROM V_NHAN_VIEN_PUBLIC
                WHERE DonViID = @DonViID AND TrangThaiHienThi = N'Đang công tác'";
            return DataProvider.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@DonViID", donViPhuTrachID) });
        }
    }
}