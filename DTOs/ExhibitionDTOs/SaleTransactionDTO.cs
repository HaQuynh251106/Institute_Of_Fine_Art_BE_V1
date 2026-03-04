namespace Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs
{
    public class SaleTransactionDTO
    {
        public int SaleId { get; set; }
        public DateTime? SaleDate { get; set; }
        public decimal SalePrice { get; set; }

        // Thông tin người mua
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }

        // Thông tin bức tranh đã mua
        public int ExhibitionSubmissionId { get; set; }
        public string ArtworkDescription { get; set; }
    }
}