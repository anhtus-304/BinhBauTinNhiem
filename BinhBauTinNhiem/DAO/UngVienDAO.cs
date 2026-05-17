using System;
using System.Data;
using System.Data.SqlClient;

namespace BinhBauTinNhiem.DAO
{
    public class UngVienDAO
    {
        public DataTable LayDanhSachUngVienDotHienTai()
            => DataProvider.ExecuteQuery("SELECT * FROM V_UNG_VIEN_DOT_HIEN_TAI ORDER BY ThuTu");

        public void ThemUngVien(int dotID, int nhanVienID, string moTa, int themBoiUserID, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@DotID", dotID),
                new SqlParameter("@NhanVienID", nhanVienID),
                new SqlParameter("@MoTa", moTa ?? (object)DBNull.Value),
                new SqlParameter("@ThemBoiUserID", themBoiUserID),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_ThemUngVien", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }

        public void XoaUngVien(int ungVienID, int xoaBoiUserID, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@UngVienID", ungVienID),
                new SqlParameter("@XoaBoiUserID", xoaBoiUserID),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_XoaUngVien", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }

        public void SuaMoTaUngVien(int ungVienID, string moTaMoi, int suaBoiUserID, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@UngVienID", ungVienID),
                new SqlParameter("@MoTaMoi", moTaMoi ?? (object)DBNull.Value),
                new SqlParameter("@SuaBoiUserID", suaBoiUserID),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_SuaMoTaUngVien", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }
    }
}