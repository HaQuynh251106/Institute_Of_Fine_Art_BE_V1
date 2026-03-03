namespace Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs
{
    public class EvaluationRequest
    {
        public int SubmissionId { get; set; }
        public int StaffId { get; set; }

        public double BestPoint { get; set; }
        public double GoodPoint { get; set; }
        public double PositivePoint { get; set; }
        public double NegativePoint { get; set; }

        public string? Comment { get; set; }
    }
}