using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace BinhBauTinNhiem.DAO
{
    public class UserDAO
    {
        // Lấy danh sách user (dành cho Ban TC, Giám sát)
        public DataTable LayDanhSachUsers(int? roleID = null)
        {
            SqlParameter[] param = { new SqlParameter("@RoleID", roleID.HasValue ? (object)roleID.Value : DBNull.Value) };
            return DataProvider.ExecuteQuery("sp_LayDanhSachUsers", param, CommandType.StoredProcedure);
        }

        public void TaoTaiKhoan(string username, string passwordHash, string salt, int roleID, int? nhanVienID, int? donViPhuTrachID, int taoBoiUserID, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@Username", username),
                new SqlParameter("@PasswordHash", passwordHash),
                new SqlParameter("@Salt", salt),
                new SqlParameter("@RoleID", roleID),
                new SqlParameter("@NhanVienID", nhanVienID ?? (object)DBNull.Value),
                new SqlParameter("@DonViPhuTrachID", donViPhuTrachID ?? (object)DBNull.Value),
                new SqlParameter("@TaoBoiUserID", taoBoiUserID),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_TaoTaiKhoan", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }

        public void KhoaTaiKhoan(int targetUserID, int khoaBoiUserID, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@TargetUserID", targetUserID),
                new SqlParameter("@KhoaBoiUserID", khoaBoiUserID),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_KhoaTaiKhoan", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }

        public void MoKhoaTaiKhoan(int targetUserID, int moKhoaBoiUserID, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@TargetUserID", targetUserID),
                new SqlParameter("@MoKhoaBoiUserID", moKhoaBoiUserID),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_MoKhoaTaiKhoan", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }

        public void SuaUser(int userID, int? roleIDMoi, int? donViPhuTrachIDMoi, bool? isActiveMoi, int suaBoiUserID, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@UserID", userID),
                new SqlParameter("@RoleIDMoi", roleIDMoi ?? (object)DBNull.Value),
                new SqlParameter("@DonViPhuTrachIDMoi", donViPhuTrachIDMoi ?? (object)DBNull.Value),
                new SqlParameter("@IsActiveMoi", isActiveMoi.HasValue ? (object)(isActiveMoi.Value ? 1 : 0) : DBNull.Value),
                new SqlParameter("@SuaBoiUserID", suaBoiUserID),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_SuaUser", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }

        public void XoaUser(int targetUserID, int xoaBoiUserID, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@UserID", targetUserID),
                new SqlParameter("@XoaBoiUserID", xoaBoiUserID),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_XoaUser", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }

        public void DoiMatKhau(int adminUserID, int targetUserID, string newPasswordHash, string newSalt, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@AdminUserID", adminUserID),
                new SqlParameter("@TargetUserID", targetUserID),
                new SqlParameter("@NewPasswordHash", newPasswordHash),
                new SqlParameter("@NewSalt", newSalt),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_DoiMatKhau", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }

        public bool DangNhap(string username, string passwordHash, out int userID, out int roleID, out int? nhanVienID, out int? donViPhuTrachID, out string message)
        {
            userID = 0; roleID = 0; nhanVienID = null; donViPhuTrachID = null;
            try
            {
                using (SqlConnection conn = DataProvider.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("sp_DangNhap", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@PasswordHash", passwordHash);
                        cmd.Parameters.AddWithValue("@DiaChiIP", DBNull.Value);
                        SqlParameter uidParam = new SqlParameter("@UserID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                        SqlParameter ridParam = new SqlParameter("@RoleID", SqlDbType.Int) { Direction = ParameterDirection.Output };
                        SqlParameter kqParam = new SqlParameter("@KetQua", SqlDbType.NVarChar, 100) { Direction = ParameterDirection.Output };
                        cmd.Parameters.Add(uidParam);
                        cmd.Parameters.Add(ridParam);
                        cmd.Parameters.Add(kqParam);
                        cmd.ExecuteNonQuery();

                        message = kqParam.Value.ToString();
                        if (message == "THANH_CONG")
                        {
                            userID = Convert.ToInt32(uidParam.Value);
                            roleID = Convert.ToInt32(ridParam.Value);
                            string getInfo = "SELECT NhanVienID, DonViPhuTrachID FROM USERS WHERE UserID = @UserID";
                            using (SqlCommand cmdInfo = new SqlCommand(getInfo, conn))
                            {
                                cmdInfo.Parameters.AddWithValue("@UserID", userID);
                                using (SqlDataReader reader = cmdInfo.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        nhanVienID = reader["NhanVienID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["NhanVienID"]);
                                        donViPhuTrachID = reader["DonViPhuTrachID"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["DonViPhuTrachID"]);
                                    }
                                }
                            }
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                message = "Lỗi hệ thống: " + ex.Message;
                return false;
            }
        }

        public static string ComputeSHA256(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString().ToUpper();
            }
        }
    }
}