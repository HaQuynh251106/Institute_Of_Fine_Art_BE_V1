using Microsoft.AspNetCore.Http;

namespace Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs
{
    public class SubmissionUpdateDTO
    {
        // ImageFile có dấu chấm hỏi (?) nghĩa là sinh viên có quyền KHÔNG đổi ảnh, chỉ đổi text
        public IFormFile? ImageFile { get; set; }

        public string Description { get; set; }
        public string Quotation { get; set; }
        public string Story { get; set; }
        public string Poem { get; set; }
    }
}