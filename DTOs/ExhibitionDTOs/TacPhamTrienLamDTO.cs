namespace Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs
{
    public class TacPhamTrienLamDto
    {
        public int Id { get; set; }
        public string TenTacPham { get; set; }
        public string TacGia { get; set; }
        public int ExhibitionId { get; set; }
        public string TenTrienLam { get; set; }
    }
}
