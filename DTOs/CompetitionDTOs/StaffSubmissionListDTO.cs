using System;

namespace Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs
{
    // BẮT BUỘC PHẢI CÓ CHỮ "public" Ở ĐÂY
    public class StaffSubmissionListDTO
    {
        public int SubmissionId { get; set; }
        public string StudentName { get; set; }
        public string ImagePath { get; set; }
        public DateTime SubmitDate { get; set; }
        public bool IsLate { get; set; }

        // 4 trường bổ sung để React lấy data
        public string Description { get; set; }
        public string Quotation { get; set; }
        public string Story { get; set; }
        public string Poem { get; set; }
    }
}