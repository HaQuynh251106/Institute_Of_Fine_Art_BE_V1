using Institute_Of_Fine_Art_BE.Models;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo
{
    public class TrienLamRepository : ITrienLamRepository
    {
        private readonly AppDbContext _context;

        public TrienLamRepository(AppDbContext context)
        {
            _context = context;
        }

        // =========================
        // GET ALL
        // =========================
        public async Task<IEnumerable<TrienLam>> GetAllAsync()
        {
            return await _context.TrienLams.ToListAsync();
        }

        // =========================
        // GET BY ID
        // =========================
        public async Task<TrienLam?> GetByIdAsync(int id)
        {
            return await _context.TrienLams
                .FirstOrDefaultAsync(x => x.ExhibitionId == id);
        }

        // =========================
        // CREATE
        // =========================
        public async Task<TrienLam> CreateAsync(TrienLam trienLam)
        {
            _context.TrienLams.Add(trienLam);
            await _context.SaveChangesAsync();
            return trienLam;
        }

        // =========================
        // UPDATE
        // =========================
        public async Task<TrienLam?> UpdateAsync(int id, TrienLam trienLam)
        {
            var existing = await _context.TrienLams.FindAsync(id);
            if (existing == null)
                return null;

            existing.ExhibitionName = trienLam.ExhibitionName;
            existing.Description = trienLam.Description;
            existing.Location = trienLam.Location;
            existing.StartDate = trienLam.StartDate;
            existing.EndDate = trienLam.EndDate;

            await _context.SaveChangesAsync();
            return existing;
        }

        // =========================
        // DELETE
        // =========================
        public async Task<bool> DeleteAsync(int id)
        {
            var trienLam = await _context.TrienLams.FindAsync(id);
            if (trienLam == null)
                return false;

            _context.TrienLams.Remove(trienLam);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}