namespace Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs
{
    public class ExhibitionCreateDTO
    {
        public string ExhibitionName { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        // Nhớ dùng DateOnly? cho chuẩn khớp với Database của bạn nhé
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}