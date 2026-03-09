using System.Text.Json.Serialization; // Thêm thư viện này nếu muốn dùng [JsonIgnore]

namespace Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs
{
    public class EvaluationCreateDTO
    {
        public int SubmissionId { get; set; }

        // Đã đổi StaffId thành ExaminerId để khớp với logic trong ExaminerController
        public int ExaminerId { get; set; }

        public decimal Score { get; set; }

        public string? Mark { get; set; } // Xếp loại (VD: A, B, C hoặc Xuất sắc, Khá...)

        public string? PositiveRemark { get; set; }

        public string? NegativeRemark { get; set; }

        public string? AreasOfImprovement { get; set; }
        public int? StaffId { get; internal set; }
        public int ContestId { get; set; }
    }
}