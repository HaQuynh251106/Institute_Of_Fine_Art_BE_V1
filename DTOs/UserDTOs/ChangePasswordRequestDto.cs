namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    public class ChangePasswordRequestDto
    {
        public int UserId { get; set; }
        public string OldPassword { get; set; } = null!; // Cần cái này để check pass cũ
        public string NewPassword { get; set; } = null!;
    }
}