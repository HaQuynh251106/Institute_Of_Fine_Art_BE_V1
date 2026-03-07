namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    public class CreateStaffDto
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Position { get; set; }
        public string? HandledClass { get; set; }
        public string? HandledSubject { get; set; }
    }
}