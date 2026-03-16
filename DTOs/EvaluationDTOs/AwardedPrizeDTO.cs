namespace Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs
{
    public class AwardedPrizeDTO
    {
        public int StudentPrizeId { get; set; } // ID để xóa/sửa
        public string StudentName { get; set; }
        public string PrizeName { get; set; }
        public string PrizeValue { get; set; }
        public string ImagePath { get; set; } // Tranh đoạt giải
        public DateTime AwardDate { get; set; }
    }
}