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

        // 🛑 BỔ SUNG: API lấy TOÀN BỘ danh sách triển lãm (Cho Manager)
        public async Task<IEnumerable<PublicExhibitionDTO>> GetAllExhibitionsAsync()
        {
            return await _context.TrienLams
                .OrderByDescending(t => t.StartDate) // Mới nhất lên đầu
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

        // API 1: Lấy danh sách triển lãm đang hoặc sắp diễn ra (Cho Public/Guest)
        public async Task<IEnumerable<PublicExhibitionDTO>> GetActiveExhibitionsAsync()
        {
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
                .Include(t => t.Submission)
                    .ThenInclude(s => s.Student)
                .Include(t => t.Submission.DanhGia)
                .Where(t => t.ExhibitionId == exhibitionId)
                .Select(t => new ExhibitionArtworkDTO
                {
                    ExhibitionSubmissionId = t.ExhibitionSubmissionId,
                    ImagePath = "https://localhost:7292" + t.Submission.ImagePath,
                    AuthorName = t.Submission.Student.FullName,
                    ArtworkDescription = t.Submission.Description,
                    Price = t.Price ?? 0,
                    IsSold = t.IsSold ?? false,
                    Mark = t.Submission.DanhGia.OrderByDescending(e => e.EvaluationId).Select(e => e.Mark).FirstOrDefault()
                })
                .ToListAsync();
        }

        public async Task<TrienLam> GetExhibitionByIdAsync(int id)
        {
            return await _context.TrienLams
                .Include(t => t.TacPhamTrienLams)
                .FirstOrDefaultAsync(t => t.ExhibitionId == id);
        }

        public async Task<TrienLam> CreateExhibitionAsync(TrienLam trienLam)
        {
            _context.TrienLams.Add(trienLam);
            await _context.SaveChangesAsync();
            return trienLam;
        }

        public async Task UpdateExhibitionAsync(TrienLam trienLam)
        {
            _context.TrienLams.Update(trienLam);
            await _context.SaveChangesAsync();
        }

        public async Task<string?> DeleteExhibitionAsync(int id)
        {
            var exhibition = await GetExhibitionByIdAsync(id);
            if (exhibition == null) return "Không tìm thấy triển lãm.";

            if (exhibition.TacPhamTrienLams != null && exhibition.TacPhamTrienLams.Any())
            {
                return "Không thể xóa! Triển lãm này đang có tác phẩm được trưng bày.";
            }

            _context.TrienLams.Remove(exhibition);
            await _context.SaveChangesAsync();
            return null;
        }

        public async Task<string?> AddArtworkToExhibitionAsync(ExhibitionArtworkCreateDTO dto)
        {
            var exhibition = await _context.TrienLams.FindAsync(dto.ExhibitionId);
            if (exhibition == null) return "Triển lãm không tồn tại.";

            var submission = await _context.BaiNops.FindAsync(dto.SubmissionId);
            if (submission == null) return "Bức tranh không tồn tại trong hệ thống.";

            var isAlreadyDisplayed = await _context.TacPhamTrienLams
                .AnyAsync(t => t.SubmissionId == dto.SubmissionId);

            if (isAlreadyDisplayed) return "Bức tranh này hiện đang được trưng bày ở một triển lãm khác.";

            var newArtwork = new TacPhamTrienLam
            {
                ExhibitionId = dto.ExhibitionId,
                SubmissionId = dto.SubmissionId,
                Price = dto.Price,
                IsSold = false,
                IsPaid = false
            };

            _context.TacPhamTrienLams.Add(newArtwork);
            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<string?> RemoveArtworkFromExhibitionAsync(int exhibitionSubmissionId)
        {
            var artwork = await _context.TacPhamTrienLams.FindAsync(exhibitionSubmissionId);

            if (artwork == null) return "Không tìm thấy tác phẩm trên kệ trưng bày.";

            if (artwork.IsSold == true)
            {
                return "Không thể gỡ xuống! Tác phẩm này đã được bán thành công.";
            }

            _context.TacPhamTrienLams.Remove(artwork);
            await _context.SaveChangesAsync();

            return null;
        }

        public async Task<List<ExhibitionArtworkDTO>> GetTop10BestArtworksAsync()
        {
            return await _context.BaiNops
                .Include(b => b.Student)
                .Include(b => b.DanhGia)
                .Where(b => b.DanhGia.Any(d => d.Mark == "Best") &&
                            !_context.TacPhamTrienLams.Any(t => t.SubmissionId == b.SubmissionId))
                .Select(b => new ExhibitionArtworkDTO
                {
                    SubmissionId = b.SubmissionId,
                    ImagePath = b.ImagePath,
                    AuthorName = b.Student.FullName,
                    Mark = "Best",
                    Score = b.DanhGia.Average(d => d.Score ?? 0)
                })
                .Take(10)
                .ToListAsync();
        }

        public async Task<ExhibitionArtworkDTO> GetArtworkDetailAsync(int id)
        {
            var art = await _context.TacPhamTrienLams
                .Include(t => t.Submission)
                    .ThenInclude(s => s.Student)
                .Include(t => t.Submission.DanhGia)
                .Where(t => t.SubmissionId == id || t.ExhibitionSubmissionId == id)
                .Select(t => new ExhibitionArtworkDTO
                {
                    ExhibitionSubmissionId = t.ExhibitionSubmissionId,
                    SubmissionId = t.SubmissionId ?? 0,
                    ImagePath = t.Submission.ImagePath,
                    AuthorName = t.Submission.Student.FullName,
                    ArtworkDescription = t.Submission.Description,
                    Price = t.Price ?? 0,
                    IsSold = t.IsSold ?? false,
                    Mark = t.Submission.DanhGia.FirstOrDefault().Mark ?? "Best"
                })
                .FirstOrDefaultAsync();

            return art;
        }
    }
}