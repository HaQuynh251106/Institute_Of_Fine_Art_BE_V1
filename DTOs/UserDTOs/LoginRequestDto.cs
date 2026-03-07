namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    // DTO nhận dữ liệu từ client khi đăng nhập
    public class LoginRequestDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}