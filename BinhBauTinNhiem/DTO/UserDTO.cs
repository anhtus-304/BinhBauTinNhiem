using System;
namespace BinhBauTinNhiem.DTO
{
    public class UserDTO
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string TenRole { get; set; }
        public int RoleID { get; set; }
        public string HoTen { get; set; }
        public string DonViPhuTrach { get; set; }
        public bool IsLocked { get; set; }
        public bool IsActive { get; set; }
        public DateTime NgayTao { get; set; }
    }
}