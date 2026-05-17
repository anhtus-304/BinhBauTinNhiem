using System;
using System.Data;
using BinhBauTinNhiem.DAO;

namespace BinhBauTinNhiem.BUS
{
    public class UserBUS
    {
        private UserDAO dao = new UserDAO();

        public DataTable GetUsers(int? roleID = null)
        {
            if (UserSession.RoleID != 1 && UserSession.RoleID != 5)
                throw new UnauthorizedAccessException("Không có quyền.");
            return dao.LayDanhSachUsers(roleID);
        }

        public void TaoTaiKhoan(string username, string passwordRaw, string salt, int roleID, int? nvID, int? donViID, out string ketQua)
        {
            if (UserSession.RoleID != 1) throw new UnauthorizedAccessException("Chỉ Ban Tổ Chức mới được tạo tài khoản.");
            string hash = UserDAO.ComputeSHA256(passwordRaw);
            dao.TaoTaiKhoan(username, hash, salt, roleID, nvID, donViID, UserSession.UserID, out ketQua);
        }

        public void KhoaTaiKhoan(int targetUserID, out string ketQua)
        {
            if (UserSession.RoleID != 1) throw new UnauthorizedAccessException("Không có quyền.");
            dao.KhoaTaiKhoan(targetUserID, UserSession.UserID, out ketQua);
        }

        public void MoKhoaTaiKhoan(int targetUserID, out string ketQua)
        {
            if (UserSession.RoleID != 1) throw new UnauthorizedAccessException("Không có quyền.");
            dao.MoKhoaTaiKhoan(targetUserID, UserSession.UserID, out ketQua);
        }

        public void SuaUser(int userID, int? role, int? donVi, bool? active, out string ketQua)
        {
            if (UserSession.RoleID != 1) throw new UnauthorizedAccessException("Không có quyền.");
            dao.SuaUser(userID, role, donVi, active, UserSession.UserID, out ketQua);
        }

        public void XoaUser(int targetUserID, out string ketQua)
        {
            if (UserSession.RoleID != 1) throw new UnauthorizedAccessException("Không có quyền.");
            dao.XoaUser(targetUserID, UserSession.UserID, out ketQua);
        }

        public void DoiMatKhau(int target, string newPass, string newSalt, out string ketQua)
        {
            if (UserSession.RoleID != 1) throw new UnauthorizedAccessException("Không có quyền.");
            string hash = UserDAO.ComputeSHA256(newPass);
            dao.DoiMatKhau(UserSession.UserID, target, hash, newSalt, out ketQua);
        }
    }
}