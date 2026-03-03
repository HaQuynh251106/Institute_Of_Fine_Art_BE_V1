using Institute_Of_Fine_Art_BE.Models;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo
{
    public class TacPhamTrienLamRepository : ITacPhamTrienLamRepository
    {
        private readonly AppDbContext _context;

        public TacPhamTrienLamRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TacPhamTrienLam>> GetAllAsync()
        {
            return await _context.TacPhamTrienLams
                .Include(x => x.Exhibition)
                .Include(x => x.Submission)
                .ToListAsync();
        }

        public async Task<TacPhamTrienLam?> GetByIdAsync(int id)
        {
            return await _context.TacPhamTrienLams
                .Include(x => x.Exhibition)
                .Include(x => x.Submission)
                .FirstOrDefaultAsync(x => x.ExhibitionSubmissionId == id);
        }

        public async Task<IEnumerable<TacPhamTrienLam>> GetByTrienLamIdAsync(int exhibitionId)
        {
            return await _context.TacPhamTrienLams
                .Where(x => x.ExhibitionId == exhibitionId)
                .ToListAsync();
        }

        public async Task<TacPhamTrienLam> CreateAsync(TacPhamTrienLam tacPham)
        {
            _context.TacPhamTrienLams.Add(tacPham);
            await _context.SaveChangesAsync();
            return tacPham;
        }

        public async Task<TacPhamTrienLam?> UpdateAsync(int id, TacPhamTrienLam tacPham)
        {
            var existing = await _context.TacPhamTrienLams.FindAsync(id);
            if (existing == null)
                return null;

            existing.Price = tacPham.Price;
            existing.IsSold = tacPham.IsSold;
            existing.IsPaid = tacPham.IsPaid;
            existing.ExhibitionId = tacPham.ExhibitionId;
            existing.SubmissionId = tacPham.SubmissionId;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var tacPham = await _context.TacPhamTrienLams.FindAsync(id);
            if (tacPham == null)
                return false;

            _context.TacPhamTrienLams.Remove(tacPham);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}