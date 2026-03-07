namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // Trả về Role để Frontend phân quyền UI
    }
}
