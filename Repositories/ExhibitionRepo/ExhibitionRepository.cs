using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo
{
    public class ExhibitionRepository : IExhibitionRepository
    {
        private readonly AppDbContext _context;

        public ExhibitionRepository(AppDbContext context)
        {
            _context = context;
        }

        // API 1: Lấy danh sách triển lãm đang hoặc sắp diễn ra
        public async Task<IEnumerable<PublicExhibitionDTO>> GetActiveExhibitionsAsync()
        {
            // Chuyển DateTime.Now về DateOnly để so sánh chuẩn với DB
            var today = DateOnly.FromDateTime(DateTime.Now);

            return await _context.TrienLams
                .Where(t => t.EndDate >= today)
                .OrderBy(t => t.StartDate)
                .Select(t => new PublicExhibitionDTO
                {
                    ExhibitionId = t.ExhibitionId,
                    ExhibitionName = t.ExhibitionName,
                    Description = t.Description,
                    Location = t.Location,
                    StartDate = t.StartDate,
                    EndDate = t.EndDate
                })
                .ToListAsync();
        }

        // API 2: Lấy danh sách tranh trong một triển lãm
        public async Task<IEnumerable<ExhibitionArtworkDTO>> GetArtworksByExhibitionIdAsync(int exhibitionId)
        {
            return await _context.TacPhamTrienLams
                .Include(t => t.Submission) // Chuẩn xác: Móc từ Tác Phẩm sang Bài Nộp
                    .ThenInclude(s => s.Student) // Chuẩn xác: Từ Bài Nộp móc sang Học Viên
                .Where(t => t.ExhibitionId == exhibitionId)
                .Select(t => new ExhibitionArtworkDTO
                {
                    ExhibitionSubmissionId = t.ExhibitionSubmissionId, // Chuẩn xác theo DB
                    ImagePath = t.Submission.ImagePath,
                    AuthorName = t.Submission.Student.FullName, // Lấy tên thật của tác giả
                    ArtworkDescription = t.Submission.Description,
                    Price = t.Price ?? 0,
                    IsSold = t.IsSold ?? false
                })
                .ToListAsync();
        }
    }
}