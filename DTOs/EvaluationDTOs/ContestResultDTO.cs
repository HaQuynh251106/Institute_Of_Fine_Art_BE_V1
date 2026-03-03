namespace Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs
{
    public class ContestResultDTO
    {
        public int Rank { get; set; } // Hạng (1, 2, 3...)
        public int SubmissionId { get; set; }
        public int? StudentId { get; set; }
        public string StudentName { get; set; }
        public string ImagePath { get; set; }
        public int TotalEvaluations { get; set; } // Số lượng giám khảo đã chấm bài này
        public decimal AverageScore { get; set; } // Điểm trung bình
    }
}