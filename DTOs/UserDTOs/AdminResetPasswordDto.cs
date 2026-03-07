namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    public class AdminResetPasswordDto
    {
        public int UserId { get; set; }
        public string NewPassword { get; set; } = null!;
    }
}