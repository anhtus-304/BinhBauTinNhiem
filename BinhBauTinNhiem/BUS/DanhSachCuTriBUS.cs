using System;
using System.Data;
using BinhBauTinNhiem.DAO;

namespace BinhBauTinNhiem.BUS
{
    public class DanhSachCuTriBUS
    {
        private DanhSachCuTriDAO dao = new DanhSachCuTriDAO();

        public DataTable GetDanhSachCuTri()
        {
            if (UserSession.RoleID != 2) throw new UnauthorizedAccessException("Chỉ Tổ lập danh sách mới được xem.");
            int dotID = new DotBinhBauDAO().GetActiveDotID();
            if (dotID == -1 || !UserSession.DonViPhuTrachID.HasValue)
                throw new Exception("Không có đợt hiện tại hoặc chưa gán đơn vị phụ trách.");
            return dao.LayDanhSachCuTriCuaDonVi(dotID, UserSession.DonViPhuTrachID.Value);
        }

        public void XacNhan(out string ketQua)
        {
            if (UserSession.RoleID != 2) throw new UnauthorizedAccessException("Không có quyền.");
            int dotID = new DotBinhBauDAO().GetActiveDotID();
            if (dotID == -1 || !UserSession.DonViPhuTrachID.HasValue)
                throw new Exception("Không có đợt hiện tại hoặc chưa gán đơn vị.");
            dao.XacNhanDanhSach(dotID, UserSession.DonViPhuTrachID.Value, UserSession.UserID, out ketQua);
        }
    }
}