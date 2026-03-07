using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo
{
    public class CompetitionRepository : ICompetitionRepository
    {
        private readonly AppDbContext _context;

        public CompetitionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UpcomingCompetitionDTO>> GetUpcomingCompetitionsAsync()
        {
            // GIẢI THÍCH SỬA ĐỔI:
            // Thay vì dùng c.StartDate > DateTime.Now (chỉ lấy cuộc thi chưa bắt đầu),
            // Ta đổi thành c.EndDate >= DateTime.Now.
            // Như vậy sẽ lấy được CẢ cuộc thi đang diễn ra VÀ cuộc thi sắp diễn ra (chưa kết thúc).
            var upcomingContests = await _context.CuocThis
                .Where(c => c.EndDate >= DateTime.Now)
                .OrderBy(c => c.StartDate) // Tùy chọn: Sắp xếp để cuộc thi diễn ra sớm nhất lên đầu
                .Select(c => new UpcomingCompetitionDTO
                {
                    ContestId = c.ContestId,
                    ContestName = c.ContestName,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    PrizeDescription = c.PrizeDescription
                })
                .ToListAsync();

            return upcomingContests;
        }

        public async Task<IEnumerable<CuocThi>> GetAllCompetitionsAsync()
        {
            // Lấy tất cả cuộc thi, sắp xếp cuộc thi mới nhất lên đầu
            return await _context.CuocThis
                .OrderByDescending(c => c.StartDate)
                .ToListAsync();
        }

        public async Task<CuocThi> CreateCompetitionAsync(CuocThi cuocThi)
        {
            _context.CuocThis.Add(cuocThi);
            await _context.SaveChangesAsync();
            return cuocThi;
        }

        public async Task<CuocThi> GetCompetitionByIdAsync(int id)
        {
            // Dùng Include(c => c.BaiNops) để lấy kèm danh sách bài nộp, phục vụ cho việc kiểm tra trước khi xóa
            return await _context.CuocThis
                .Include(c => c.BaiNops)
                .FirstOrDefaultAsync(c => c.ContestId == id);
        }

        public async Task UpdateCompetitionAsync(CuocThi cuocThi)
        {
            _context.CuocThis.Update(cuocThi);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteCompetitionAsync(CuocThi cuocThi)
        {
            _context.CuocThis.Remove(cuocThi);
            await _context.SaveChangesAsync();
        }
    }
}