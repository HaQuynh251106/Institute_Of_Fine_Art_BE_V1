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
        public async Task<TrienLam> GetExhibitionByIdAsync(int id)
        {
            // Lấy kèm danh sách tác phẩm để lát nữa check điều kiện xóa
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

            // BẪY PHÒNG THỦ: Không cho xóa nếu triển lãm đã có tranh trưng bày
            if (exhibition.TacPhamTrienLams != null && exhibition.TacPhamTrienLams.Any())
            {
                return "Không thể xóa! Triển lãm này đang có tác phẩm được trưng bày.";
            }

            _context.TrienLams.Remove(exhibition);
            await _context.SaveChangesAsync();
            return null; // Trả về null nghĩa là xóa thành công
        }
        public async Task<string?> AddArtworkToExhibitionAsync(ExhibitionArtworkCreateDTO dto)
        {
            // BẪY KIỂM TRA 1: Triển lãm có tồn tại không?
            var exhibition = await _context.TrienLams.FindAsync(dto.ExhibitionId);
            if (exhibition == null) return "Triển lãm không tồn tại.";

            // BẪY KIỂM TRA 2: Bức tranh có tồn tại trong bảng Bài Nộp không?
            var submission = await _context.BaiNops.FindAsync(dto.SubmissionId);
            if (submission == null) return "Bức tranh không tồn tại trong hệ thống.";

            // BẪY KIỂM TRA 3: Bức tranh này đã được đưa vào một triển lãm nào đó chưa? 
            // Tránh việc 1 bức tranh vừa bán ở phòng A, lại vừa bán ở phòng B
            var isAlreadyDisplayed = await _context.TacPhamTrienLams
                .AnyAsync(t => t.SubmissionId == dto.SubmissionId);

            if (isAlreadyDisplayed) return "Bức tranh này hiện đang được trưng bày ở một triển lãm khác.";

            // NẾU PASS QUA 3 BẪY TRÊN -> ĐƯA LÊN KỆ THÔI!
            var newArtwork = new TacPhamTrienLam
            {
                ExhibitionId = dto.ExhibitionId,
                SubmissionId = dto.SubmissionId,
                Price = dto.Price,
                IsSold = false, // Vừa đưa lên kệ thì chưa bán
                IsPaid = false  // Cũng chưa thanh toán
            };

            _context.TacPhamTrienLams.Add(newArtwork);
            await _context.SaveChangesAsync();

            return null; // Trả về null nghĩa là thành công
        }
        public async Task<string?> RemoveArtworkFromExhibitionAsync(int exhibitionSubmissionId)
        {
            var artwork = await _context.TacPhamTrienLams.FindAsync(exhibitionSubmissionId);

            // Kiểm tra xem tác phẩm có tồn tại không
            if (artwork == null) return "Không tìm thấy tác phẩm trên kệ trưng bày.";

            // BẪY PHÒNG THỦ: Không cho gỡ tác phẩm đã được bán
            if (artwork.IsSold == true)
            {
                return "Không thể gỡ xuống! Tác phẩm này đã được bán thành công.";
            }

            _context.TacPhamTrienLams.Remove(artwork);
            await _context.SaveChangesAsync();

            return null; // Thành công
        }
    }
}