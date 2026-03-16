using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Microsoft.EntityFrameworkCore;

public class AwardRepository : IAwardRepository
{
    private readonly AppDbContext _context;
    public AwardRepository(AppDbContext context) { _context = context; }

    public async Task<IEnumerable<AwardedPrizeDTO>> GetAwardedPrizesByContestAsync(int contestId)
    {
        return await _context.GiaiThuongHocViens
            .Include(g => g.Prize)
            .Include(g => g.Student)
            .Where(g => g.Prize.ContestId == contestId)
            .Select(g => new AwardedPrizeDTO
            {
                StudentPrizeId = g.StudentPrizeId,
                StudentName = g.Student.FullName,
                PrizeName = g.Prize.PrizeName,
                PrizeValue = g.Prize.PrizeValue,
                AwardDate = g.AwardDate ?? DateTime.Now
            }).ToListAsync();
    }

    public async Task<bool> AssignPrizeAsync(int studentId, int prizeId)
    {
        var award = new GiaiThuongHocVien
        {
            StudentId = studentId,
            PrizeId = prizeId,
            AwardDate = DateTime.Now
        };
        _context.GiaiThuongHocViens.Add(award);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> DeleteAwardedPrizeAsync(int id)
    {
        var item = await _context.GiaiThuongHocViens.FindAsync(id);
        if (item == null) return false;
        _context.GiaiThuongHocViens.Remove(item);
        return await _context.SaveChangesAsync() > 0;
    }
}