using Institute_Of_Fine_Art_BE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Controllers.PublicModule
{
    [Route("api/public/home")]
    [ApiController]
    public class PublicHomeController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PublicHomeController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Lấy Cuộc thi ĐANG DIỄN RA + Đếm bài nộp
        [HttpGet("ongoing")]
        public async Task<IActionResult> GetOngoingCompetition()
        {
            var today = DateTime.Now;
            var ongoing = await _context.CuocThis
                .Where(c => c.StartDate <= today && c.EndDate >= today)
                .Select(c => new {
                    c.ContestId,
                    c.ContestName,
                    c.Description,
                    c.EndDate,
                    // 🛑 ĐIỂM ĂN TIỀN CỦA ĐẶC TẢ: Đếm tổng bài nộp tự động
                    TotalSubmissions = _context.BaiNops.Count(b => b.ContestId == c.ContestId)
                })
                .FirstOrDefaultAsync(); // Lấy cuộc thi gần nhất đang diễn ra

            if (ongoing == null) return Ok(null);
            return Ok(ongoing);
        }

        // 2. Lấy danh sách Cuộc thi SẮP DIỄN RA
        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcomingCompetitions()
        {
            var today = DateTime.Now;
            var upcoming = await _context.CuocThis
                .Where(c => c.StartDate > today)
                .OrderBy(c => c.StartDate)
                .Take(3) // Lấy 3 cái gần nhất
                .Select(c => new {
                    c.ContestId,
                    c.ContestName,
                    c.StartDate,
                    c.Description
                })
                .ToListAsync();

            return Ok(upcoming);
        }

        // 3. Lấy BẢNG VÀNG DANH DỰ (Sinh viên đạt giải các mùa trước)
        [HttpGet("hall-of-fame")]
        public async Task<IActionResult> GetHallOfFame()
        {
            var winners = await _context.GiaiThuongHocViens
                .Include(g => g.Student)
                .Include(g => g.Prize)
                    .ThenInclude(p => p.Contest)
                .OrderByDescending(g => g.AwardDate)
                .Take(6) // Trưng 6 đứa lên Trang chủ cho đẹp đội hình
                .Select(g => new {
                    StudentName = g.Student.FullName,
                    PrizeName = g.Prize.PrizeName,
                    ContestName = g.Prize.Contest.ContestName,
                    AwardDate = g.AwardDate
                })
                .ToListAsync();

            return Ok(winners);
        }
    }
}