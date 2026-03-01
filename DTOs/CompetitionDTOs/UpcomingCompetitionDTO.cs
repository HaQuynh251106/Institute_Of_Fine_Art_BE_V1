namespace Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs
{
    public class UpcomingCompetitionDTO
    {
        public int ContestId { get; set; }
        public string ContestName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string PrizeDescription { get; set; }
    }
}