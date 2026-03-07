namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    // DTO này dùng để hứng dữ liệu trả về cho Frontend, che giấu PasswordHash
    public class StudentResponseDto
    {
        public int UserId { get; set; }
        public int StudentId { get; set; }
        public string Username { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Status { get; set; }
        public DateOnly? EnrollmentDate { get; set; }
        public bool? IsActive { get; set; }
    }
}