using System;
using System.Data;
using BinhBauTinNhiem.DAO;

namespace BinhBauTinNhiem.BUS
{
    public class NhanVienBUS
    {
        private NhanVienDAO dao = new NhanVienDAO();

        public DataTable GetEmployeeList()
        {
            if (UserSession.RoleID == 1 || UserSession.RoleID == 5)
                return dao.LayDanhSachNhanVienFull();
            else if (UserSession.RoleID == 2)
            {
                if (!UserSession.DonViPhuTrachID.HasValue)
                    throw new Exception("Tổ lập danh sách chưa được gán đơn vị phụ trách.");
                return dao.LayNhanVienDuDieuKien(UserSession.DonViPhuTrachID.Value);
            }
            else throw new UnauthorizedAccessException("Bạn không có quyền xem danh sách nhân viên.");
        }
    }
}