namespace Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs
{
    public class ExhibitionArtworkDTO
    {
        // ID này là khóa chính của bảng TacPhamTrienLam
        public int ExhibitionSubmissionId { get; set; }
        public int SubmissionId { get; set; }

        // Dữ liệu móc nối từ bảng BaiNop và HoSoHocVien
        public string ImagePath { get; set; }
        public string AuthorName { get; set; }
        public string? ArtworkDescription { get; set; }
        public string? Mark { get; set; }

        // Dữ liệu tiền bạc và trạng thái
        public decimal Price { get; set; }
        public bool IsSold { get; set; }
        public decimal Score { get; internal set; }
    }
}