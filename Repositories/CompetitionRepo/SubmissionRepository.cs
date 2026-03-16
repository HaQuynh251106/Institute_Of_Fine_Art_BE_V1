using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo
{
    public class SubmissionRepository : ISubmissionRepository
    {
        private readonly AppDbContext _context;

        public SubmissionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<BaiNop> SubmitArtworkAsync(BaiNop baiNop)
        {
            _context.BaiNops.Add(baiNop);
            await _context.SaveChangesAsync();
            return baiNop;
        }
        public async Task<BaiNop> GetSubmissionByIdAsync(int id)
        {
            // Dùng Include để lấy luôn thông tin CuocThi (Cần cho việc check EndDate)
            return await _context.BaiNops
                .Include(b => b.Contest)
                .FirstOrDefaultAsync(b => b.SubmissionId == id);
        }

        public async Task UpdateSubmissionAsync(BaiNop baiNop)
        {
            _context.BaiNops.Update(baiNop);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteSubmissionAsync(BaiNop baiNop)
        {
            _context.BaiNops.Remove(baiNop);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<SubmissionHistoryDTO>> GetStudentSubmissionHistoryAsync(int studentId)
        {
            // Dùng Include để lấy BaiNop -> móc sang CuocThi -> móc sang danh sách DanhGia
            var history = await _context.BaiNops
                .Include(b => b.Contest)
                .Include(b => b.DanhGia) // Lưu ý: Tên này do Scaffold tự tạo, nếu báo lỗi đỏ bạn hãy kiểm tra file BaiNop.cs xem nó tên là DanhGia hay DanhGias nhé
                .Where(b => b.StudentId == studentId)
                .OrderByDescending(b => b.SubmitDate)
                .Select(b => new SubmissionHistoryDTO
                {
                    SubmissionId = b.SubmissionId,
                    ContestName = b.Contest.ContestName,
                    ImagePath = b.ImagePath,
                    SubmitDate = b.SubmitDate ?? DateTime.Now,
                    IsLate = b.IsLate ?? false,
                    // Chuyển đổi danh sách DanhGia sang DTO
                    Evaluations = b.DanhGia.Select(d => new EvaluationDetailDTO
                    {
                        Score = d.Score ?? 0,
                        Mark = d.Mark,
                        PositiveRemark = d.PositiveRemark,
                        AreasOfImprovement = d.AreasOfImprovement
                    }).ToList()
                })
                .ToListAsync();

            return history;
        }

        public async Task<IEnumerable<StaffSubmissionListDTO>> GetSubmissionsByContestIdAsync(int contestId)
        {
            return await _context.BaiNops
                .Include(b => b.Student)
                .Where(b => b.ContestId == contestId)
                .OrderByDescending(b => b.SubmitDate)
                .Select(b => new StaffSubmissionListDTO
                {
                    SubmissionId = b.SubmissionId,
                    StudentName = b.Student.FullName,
                    ImagePath = b.ImagePath,
                    SubmitDate = b.SubmitDate ?? DateTime.Now,
                    IsLate = b.IsLate ?? false,

                    // BỔ SUNG LẤY DỮ LIỆU TỪ DATABASE RA ĐÂY:
                    Description = b.Description,
                    Quotation = b.Quotation,
                    Story = b.Story,
                    Poem = b.Poem
                })
                .ToListAsync();
        }
        public async Task<IEnumerable<StaffGradingHistoryDTO>> GetStaffGradingHistoryAsync(int staffId)
        {
            return await _context.DanhGia
                .Include(d => d.Submission)
                    .ThenInclude(s => s.Contest)
                .Include(d => d.Submission)
                    .ThenInclude(s => s.Student)
                .Where(d => d.StaffId == staffId)
                .OrderByDescending(d => d.EvaluationDate)
                .Select(d => new StaffGradingHistoryDTO
                {
                    SubmissionId = d.SubmissionId ?? 0,
                    StudentName = d.Submission.Student.FullName,
                    ContestName = d.Submission.Contest.ContestName,
                    ImagePath = d.Submission.ImagePath,
                    Score = d.Score ?? 0,
                    Mark = d.Mark,
                    Description = d.Submission.Description,
                    EvaluationDate = d.EvaluationDate ?? DateTime.Now
                })
                .ToListAsync();
        }
    }
}
