using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;
using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo
{
    public interface IExhibitionRepository
    {
        Task<IEnumerable<PublicExhibitionDTO>> GetActiveExhibitionsAsync();
        Task<IEnumerable<ExhibitionArtworkDTO>> GetArtworksByExhibitionIdAsync(int exhibitionId);
        Task<TrienLam> GetExhibitionByIdAsync(int id);
        Task<TrienLam> CreateExhibitionAsync(TrienLam trienLam);
        Task UpdateExhibitionAsync(TrienLam trienLam);
        Task<string?> DeleteExhibitionAsync(int id);
        Task<string?> AddArtworkToExhibitionAsync(ExhibitionArtworkCreateDTO dto);
        Task<string?> RemoveArtworkFromExhibitionAsync(int exhibitionSubmissionId);
        Task<List<ExhibitionArtworkDTO>> GetTop10BestArtworksAsync();
        Task<ExhibitionArtworkDTO> GetArtworkDetailAsync(int submissionId);
        Task<IEnumerable<PublicExhibitionDTO>> GetAllExhibitionsAsync();
    }
}