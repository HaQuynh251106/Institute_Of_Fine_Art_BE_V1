namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    public class CreateStudentDto
    {
        // Thông tin tài khoản
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!; // Trong đồ án nên băm (hash) mật khẩu

        // Thông tin hồ sơ
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}