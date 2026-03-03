using Microsoft.AspNetCore.Http; // Thư viện để dùng IFormFile

namespace Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs
{
    public class SubmissionCreateDTO
    {
        public int ContestId { get; set; }
        public int StudentId { get; set; }

        // IFormFile chính là kiểu dữ liệu đại diện cho File được upload lên
        public IFormFile ImageFile { get; set; }

        public string Description { get; set; }
        public string Quotation { get; set; }
        public string Story { get; set; }
        public string Poem { get; set; }
    }
}