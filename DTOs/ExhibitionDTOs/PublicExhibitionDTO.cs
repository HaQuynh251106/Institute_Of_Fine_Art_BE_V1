namespace Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs
{
    public class PublicExhibitionDTO
    {
        public int ExhibitionId { get; set; }
        public string ExhibitionName { get; set; }
        public string? Description { get; set; }
        public string? Location { get; set; }
        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
    }
}