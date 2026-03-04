namespace Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs
{
    public class SubmissionToGradeDTO
    {
        public int SubmissionId { get; set; }
        public string ImagePath { get; set; }
        public string? Description { get; set; }
        // Thông tin sinh viên nộp bài
        public string StudentName { get; set; }
        public DateTime? SubmitDate { get; set; }
        public bool IsLate { get; set; }
    }
}