namespace Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs
{
    public class SubmissionHistoryDTO
    {
        public int SubmissionId { get; set; }
        public string ContestName { get; set; } // Lấy từ bảng CuocThi
        public string ImagePath { get; set; }
        public DateTime SubmitDate { get; set; }
        public bool IsLate { get; set; }

        // Danh sách các đánh giá của giáo viên cho bài nộp này
        public List<EvaluationDetailDTO> Evaluations { get; set; }
    }

    // Class phụ để chứa chi tiết điểm số
    public class EvaluationDetailDTO
    {
        public decimal Score { get; set; }
        public string Mark { get; set; } // Best, Good, Better...
        public string PositiveRemark { get; set; }
        public string AreasOfImprovement { get; set; }
    }
}