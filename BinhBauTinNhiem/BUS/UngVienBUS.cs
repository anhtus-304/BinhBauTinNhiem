using System;
using System.Data;
using BinhBauTinNhiem.DAO;

namespace BinhBauTinNhiem.BUS
{
    public class UngVienBUS
    {
        private UngVienDAO dao = new UngVienDAO();

        public DataTable GetUngVienDotHienTai() => dao.LayDanhSachUngVienDotHienTai();

        public void ThemUngVien(int nhanVienID, string moTa, out string ketQua)
        {
            if (UserSession.RoleID != 1) throw new UnauthorizedAccessException("Chỉ Ban Tổ Chức mới được thêm.");
            int dotID = new DotBinhBauDAO().GetActiveDotID();
            if (dotID == -1) { ketQua = "Không có đợt bình bầu đang diễn ra."; return; }
            dao.ThemUngVien(dotID, nhanVienID, moTa, UserSession.UserID, out ketQua);
        }

        public void XoaUngVien(int ungVienID, out string ketQua)
        {
            if (UserSession.RoleID != 1) throw new UnauthorizedAccessException("Chỉ Ban Tổ Chức mới được xóa.");
            dao.XoaUngVien(ungVienID, UserSession.UserID, out ketQua);
        }

        public void SuaMoTa(int ungVienID, string moTaMoi, out string ketQua)
        {
            if (UserSession.RoleID != 1) throw new UnauthorizedAccessException("Chỉ Ban Tổ Chức mới được sửa.");
            dao.SuaMoTaUngVien(ungVienID, moTaMoi, UserSession.UserID, out ketQua);
        }
    }
}