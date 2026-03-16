namespace Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs
{
    public class StaffGradingHistoryDTO
    {
        public int SubmissionId { get; set; }
        public string StudentName { get; set; }
        public string ContestName { get; set; }
        public string ImagePath { get; set; }
        public decimal Score { get; set; }
        public string Mark { get; set; }
        public string Description { get; set; } // Mô tả của sinh viên
        public DateTime EvaluationDate { get; set; }
    }
}