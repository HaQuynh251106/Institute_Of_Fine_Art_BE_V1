using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo
{
    public interface ITrienLamRepository
    {
        Task<IEnumerable<TrienLam>> GetAllAsync();
        Task<TrienLam?> GetByIdAsync(int id);
        Task<TrienLam> CreateAsync(TrienLam trienLam);
        Task<TrienLam?> UpdateAsync(int id, TrienLam trienLam);
        Task<bool> DeleteAsync(int id);
    }
}
