namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    public class CreateStaffDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public int RoleId { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
    }

    public class UpdateStaffDTO
    {
        public string HoTen { get; set; }
        public string Email { get; set; }
        public bool IsActive { get; set; }
    }
}