namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    public class ChangePasswordRequestDto
    {
        public int UserId { get; set; } // ID của tài khoản cần đổi pass
        public string NewPassword { get; set; } = null!;
    }
}