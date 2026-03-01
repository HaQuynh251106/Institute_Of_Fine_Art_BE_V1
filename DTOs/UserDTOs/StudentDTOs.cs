namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    public class CreateStudentDTO
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
    }

    public class UpdateStudentDTO
    {
        public string HoTen { get; set; }
        public string Email { get; set; }
    }
}