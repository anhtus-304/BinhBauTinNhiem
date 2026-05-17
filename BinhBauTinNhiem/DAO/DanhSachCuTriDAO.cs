using System.Data;
using System.Data.SqlClient;

namespace BinhBauTinNhiem.DAO
{
    public class DanhSachCuTriDAO
    {
        public DataTable LayDanhSachCuTriCuaDonVi(int dotID, int donViID)
        {
            string query = @"
                SELECT CT.NhanVienID, NV.HoTen, NV.MaNhanVien, DV.TenDonVi, CT.IsConfirmed
                FROM DANH_SACH_CU_TRI CT
                JOIN NHAN_VIEN NV ON CT.NhanVienID = NV.NhanVienID
                JOIN DON_VI DV ON CT.DonViID = DV.DonViID
                WHERE CT.DotID = @DotID AND CT.DonViID = @DonViID";
            return DataProvider.ExecuteQuery(query, new SqlParameter[] {
                new SqlParameter("@DotID", dotID),
                new SqlParameter("@DonViID", donViID)
            });
        }

        public void XacNhanDanhSach(int dotID, int donViID, int xacNhanBoiUserID, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@DotID", dotID),
                new SqlParameter("@DonViID", donViID),
                new SqlParameter("@XacNhanBoiUserID", xacNhanBoiUserID),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_XacNhanDanhSachCuTri", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }
    }
}