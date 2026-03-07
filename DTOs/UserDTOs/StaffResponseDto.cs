namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    public class StaffResponseDto
    {
        public int UserId { get; set; }
        public int StaffId { get; set; }
        public string Username { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Position { get; set; }
        public DateOnly? JoinDate { get; set; }
        public string? HandledClass { get; set; }
        public string? HandledSubject { get; set; }
        public bool? IsActive { get; set; }
        public int RoleId { get; set; }
    }
}