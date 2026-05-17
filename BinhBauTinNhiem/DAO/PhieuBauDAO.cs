using System.Data;
using System.Data.SqlClient;

namespace BinhBauTinNhiem.DAO
{
    public class PhieuBauDAO
    {
        public DataTable LayPhieuBauCuaCuTri(int voterUserID, int dotID)
        {
            SqlParameter[] param = {
                new SqlParameter("@VoterUserID", voterUserID),
                new SqlParameter("@DotID", dotID)
            };
            return DataProvider.ExecuteQuery("sp_LayPhieuBauCuCuTri", param, CommandType.StoredProcedure);
        }

        public void BoPhieu(int voterUserID, int dotID, int[] ungVienIDs, out string ketQua)
        {
            SqlParameter[] param = {
                new SqlParameter("@VoterUserID", voterUserID),
                new SqlParameter("@DotID", dotID),
                new SqlParameter("@UngVienID_1", ungVienIDs[0]),
                new SqlParameter("@UngVienID_2", ungVienIDs[1]),
                new SqlParameter("@UngVienID_3", ungVienIDs[2]),
                new SqlParameter("@KetQua", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output }
            };
            DataProvider.ExecuteNonQuery("sp_BoPhieu", param, CommandType.StoredProcedure);
            ketQua = param[param.Length - 1].Value.ToString();
        }

        // View ẩn danh: chỉ trả về tổng số phiếu, không có thông tin người bầu
        public DataTable ThongKePhieu()
            => DataProvider.ExecuteQuery("SELECT * FROM V_THONG_KE_PHIEU ORDER BY TongSoPhieu DESC");

        // View tiến độ: ai đã bầu/chưa bầu
        public DataTable TienDoBoPhieu()
            => DataProvider.ExecuteQuery("SELECT * FROM V_TIEN_DO_BO_PHIEU ORDER BY TenDonVi, TenCuTri");

        public DataTable LayLogHeThong()
            => DataProvider.ExecuteQuery("SELECT * FROM LOG_HE_THONG ORDER BY ThoiGian DESC");
    }
}