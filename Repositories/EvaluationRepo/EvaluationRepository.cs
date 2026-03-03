using Microsoft.EntityFrameworkCore;
using Institute_Of_Fine_Art_BE.Models;

public class EvaluationRepository : IEvaluationRepository
{
    private readonly AppDbContext _context;

    public EvaluationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(DanhGia entity)
    {
        _context.DanhGias.Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task<List<DanhGia>> GetByStudentId(int studentId)
    {
        return await _context.DanhGias
            .Include(d => d.Submission)
            .Where(d => d.Submission.StudentId == studentId)
            .ToListAsync();
    }

    public async Task<List<object>> FilterByScore(double minScore)
    {
        return await _context.DanhGias
            .GroupBy(x => x.SubmissionId)
            .Select(g => new
            {
                SubmissionId = g.Key,
                AvgScore = g.Average(x =>
                    x.BestPoint +
                    x.GoodPoint +
                    x.PositivePoint -
                    x.NegativePoint)
            })
            .Where(x => x.AvgScore >= minScore)
            .ToListAsync<object>();
    }
}