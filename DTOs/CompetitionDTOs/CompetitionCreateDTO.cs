namespace Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs
{
    public class CompetitionCreateDTO
    {
        public string ContestName { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Conditions { get; set; }
        public string PrizeDescription { get; set; }
    }
}