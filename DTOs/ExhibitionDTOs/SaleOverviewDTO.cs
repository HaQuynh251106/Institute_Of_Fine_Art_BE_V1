namespace Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs
{
    public class SaleOverviewDTO
    {
        public int ExhibitionSubmissionId { get; set; }
        public string StudentName { get; set; }
        public string ImagePath { get; set; }
        public decimal Price { get; set; }
        public bool IsSold { get; set; }
        public bool IsPaid { get; set; } // Quan trọng để quản lý thanh toán cho SV

        // Thông tin khách mua (nếu đã bán)
        public string? CustomerName { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhone { get; set; }
        public decimal? SalePrice { get; set; }
        public DateTime? SaleDate { get; set; }
    }
}