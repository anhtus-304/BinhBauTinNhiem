using System.Data;

namespace BinhBauTinNhiem.DAO
{
    public class DotBinhBauDAO
    {
        public DataTable LayDotHienTai()
            => DataProvider.ExecuteQuery("SELECT * FROM DOT_BINH_BAU WHERE IsActive = 1");

        public int GetActiveDotID()
        {
            object result = DataProvider.ExecuteScalar("SELECT DotID FROM DOT_BINH_BAU WHERE IsActive = 1");
            return result != null ? (int)result : -1;
        }
    }
}