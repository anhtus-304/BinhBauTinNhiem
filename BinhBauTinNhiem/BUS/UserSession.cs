namespace BinhBauTinNhiem.BUS
{
    public static class UserSession
    {
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static int RoleID { get; set; }
        public static int? NhanVienID { get; set; }
        public static int? DonViPhuTrachID { get; set; }

        public static void Clear()
        {
            UserID = 0;
            Username = null;
            RoleID = 0;
            NhanVienID = null;
            DonViPhuTrachID = null;
        }
    }
}