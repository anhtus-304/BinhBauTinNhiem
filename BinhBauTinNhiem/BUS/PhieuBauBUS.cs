using System;
using System.Data;
using BinhBauTinNhiem.DAO;

namespace BinhBauTinNhiem.BUS
{
    public class PhieuBauBUS
    {
        private PhieuBauDAO dao = new PhieuBauDAO();

        public DataTable LayPhieuCuaToi()
        {
            if (UserSession.RoleID != 3) throw new UnauthorizedAccessException("Chỉ người đi bầu mới được xem phiếu.");
            int dotID = new DotBinhBauDAO().GetActiveDotID();
            if (dotID == -1) return null;
            return dao.LayPhieuBauCuaCuTri(UserSession.UserID, dotID);
        }

        public void BoPhieu(int[] ungVienIDs, out string ketQua)
        {
            if (UserSession.RoleID != 3) throw new UnauthorizedAccessException("Chỉ người đi bầu mới được bỏ phiếu.");
            int dotID = new DotBinhBauDAO().GetActiveDotID();
            if (dotID == -1) { ketQua = "Không có đợt bình bầu đang diễn ra."; return; }
            dao.BoPhieu(UserSession.UserID, dotID, ungVienIDs, out ketQua);
        }

        public DataTable ThongKePhieu()
        {
            if (!(UserSession.RoleID == 4 || UserSession.RoleID == 5 || UserSession.RoleID == 1))
                throw new UnauthorizedAccessException("Không có quyền xem thống kê.");
            return dao.ThongKePhieu();
        }

        public DataTable TienDoBoPhieu()
        {
            if (!(UserSession.RoleID == 4 || UserSession.RoleID == 5 || UserSession.RoleID == 1))
                throw new UnauthorizedAccessException("Không có quyền xem tiến độ.");
            return dao.TienDoBoPhieu();
        }

        public DataTable GetLogHeThong()
        {
            if (UserSession.RoleID != 5) throw new UnauthorizedAccessException("Chỉ Tổ Giám Sát mới được xem nhật ký.");
            return dao.LayLogHeThong();
        }
    }
}