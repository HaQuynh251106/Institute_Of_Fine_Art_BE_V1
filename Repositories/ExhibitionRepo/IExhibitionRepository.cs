using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;

namespace Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo
{
    public interface IExhibitionRepository
    {
        Task<IEnumerable<PublicExhibitionDTO>> GetActiveExhibitionsAsync();
        Task<IEnumerable<ExhibitionArtworkDTO>> GetArtworksByExhibitionIdAsync(int exhibitionId);
    }
}