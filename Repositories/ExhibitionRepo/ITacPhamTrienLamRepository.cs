using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo
{
    public interface ITacPhamTrienLamRepository
    {
        Task<IEnumerable<TacPhamTrienLam>> GetAllAsync();

        Task<TacPhamTrienLam?> GetByIdAsync(int id);

        Task<IEnumerable<TacPhamTrienLam>> GetByTrienLamIdAsync(int exhibitionId);

        Task<TacPhamTrienLam> CreateAsync(TacPhamTrienLam tacPham);

        Task<TacPhamTrienLam?> UpdateAsync(int id, TacPhamTrienLam tacPham);

        Task<bool> DeleteAsync(int id);
    }
}
