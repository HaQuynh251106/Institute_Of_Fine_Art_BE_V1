using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo
{
    public interface ICompetitionRepository
    {
        // Khai báo hàm lấy danh sách cuộc thi sắp diễn ra (StartDate > Hiện tại)
        Task<IEnumerable<UpcomingCompetitionDTO>> GetUpcomingCompetitionsAsync();
        Task<IEnumerable<CuocThi>> GetAllCompetitionsAsync();
        Task<CuocThi> CreateCompetitionAsync(CuocThi cuocThi);
        Task<CuocThi> GetCompetitionByIdAsync(int id);
        Task UpdateCompetitionAsync(CuocThi cuocThi);
        Task DeleteCompetitionAsync(CuocThi cuocThi);
    }
}