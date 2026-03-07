namespace Institute_Of_Fine_Art_BE.DTOs.UserDTOs
{
    // DTO này dùng để nhận dữ liệu khi Admin muốn sửa thông tin học viên
    public class UpdateStudentDto
    {
        public string FullName { get; set; } = null!;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Status { get; set; }
    }
}