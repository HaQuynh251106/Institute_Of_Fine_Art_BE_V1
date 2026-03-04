namespace Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs
{
    public class ExhibitionArtworkCreateDTO
    {
        public int ExhibitionId { get; set; }
        public int SubmissionId { get; set; }
        public decimal Price { get; set; }
    }
}