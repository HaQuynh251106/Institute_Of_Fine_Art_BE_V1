using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Repositories.EvaluationRepo
{
    public class EvaluationRepository : IEvaluationRepository
    {
        private readonly AppDbContext _context;

        public EvaluationRepository(AppDbContext context)
        {
            _context = context;
        }

        // Hàm 1: Lấy danh sách bài nộp để giám khảo xem
        public async Task<IEnumerable<SubmissionToGradeDTO>> GetSubmissionsByContestAsync(int contestId)
        {
            return await _context.BaiNops
                .Include(b => b.Student) // Móc nối để lấy tên Học viên
                .Where(b => b.ContestId == contestId)
                .Select(b => new SubmissionToGradeDTO
                {
                    SubmissionId = b.SubmissionId,
                    ImagePath = b.ImagePath,
                    Description = b.Description,
                    StudentName = b.Student.FullName,
                    SubmitDate = b.SubmitDate,
                    IsLate = b.IsLate ?? false
                })
                .ToListAsync();
        }

        // Hàm 2: Xử lý lưu điểm số vào Database
        public async Task<string?> SubmitEvaluationAsync(EvaluationCreateDTO dto)
        {
            // BẪY 1: Kiểm tra xem bài nộp có tồn tại không
            var submission = await _context.BaiNops.FindAsync(dto.SubmissionId);
            if (submission == null) return "Bài nộp không tồn tại.";

            // BẪY 2: Kiểm tra xem Giám khảo này có nằm trong Hội đồng của Cuộc thi này không
            var isAuthorized = await _context.HoiDongChamThis
                .AnyAsync(h => h.ContestId == submission.ContestId && h.StaffId == dto.StaffId);

            if (!isAuthorized) return "Giám khảo không có quyền chấm bài cho cuộc thi này.";

            // BẪY 3: Kiểm tra xem Giám khảo này đã chấm bài này chưa (tránh chấm 2 lần)
            var alreadyEvaluated = await _context.DanhGia
                .AnyAsync(d => d.SubmissionId == dto.SubmissionId && d.StaffId == dto.StaffId);

            if (alreadyEvaluated) return "Bạn đã chấm điểm cho bài nộp này rồi. Vui lòng sử dụng tính năng cập nhật nếu muốn sửa.";

            // Tạo bản ghi Đánh giá mới
            var evaluation = new DanhGia
            {
                SubmissionId = dto.SubmissionId,
                StaffId = dto.StaffId,
                Score = dto.Score,
                Mark = dto.Mark,
                PositiveRemark = dto.PositiveRemark,
                NegativeRemark = dto.NegativeRemark,
                AreasOfImprovement = dto.AreasOfImprovement,
                EvaluationDate = DateTime.Now // Tự động lấy giờ hiện tại
            };

            _context.DanhGia.Add(evaluation);
            await _context.SaveChangesAsync();

            return null; // Thành công
        }
        // Trong file EvaluationRepository.cs

        public async Task<IEnumerable<ContestResultDTO>> GetContestResultsAsync(int contestId)
        {
            // Cài đặt số lượng giám khảo tối thiểu ở đây
            const int MIN_EXAMINERS = 3;

            var results = await _context.BaiNops
                .Where(b => b.ContestId == contestId)
                .Include(b => b.DanhGia)
                .Include(b => b.Student)
                .Select(b => new ContestResultDTO
                {
                    StudentId = b.StudentId,
                    SubmissionId = b.SubmissionId,
                    StudentName = b.Student.FullName,
                    ImagePath = b.ImagePath,
                    TotalEvaluations = b.DanhGia.Count(),
                    // Chỉ tính điểm trung bình nếu đủ số lượng giám khảo
                    AverageScore = b.DanhGia.Count() >= MIN_EXAMINERS
                                   ? b.DanhGia.Average(d => d.Score ?? 0)
                                   : 0
                })
                // Sắp xếp: Ưu tiên những bài đủ điều kiện (Score > 0) và điểm cao
                .OrderByDescending(r => r.AverageScore)
                .ToListAsync();

            int currentRank = 1;
            foreach (var item in results)
            {
                // Chỉ gắn hạng cho những bài đủ điều kiện giám khảo
                if (item.AverageScore > 0)
                {
                    item.Rank = currentRank++;
                }
                else
                {
                    item.Rank = 0; // Đánh dấu là chưa đủ điều kiện xếp hạng
                }
            }

            return results;
        }

        public async Task<string?> AwardPrizesAsync(int contestId)
        {
            const int MIN_EXAMINERS = 3; // Phải khớp với hàm trên

            var alreadyAwarded = await _context.GiaiThuongHocViens
                .Include(g => g.Prize)
                .AnyAsync(g => g.Prize.ContestId == contestId);

            if (alreadyAwarded) return "Cuộc thi này đã được trao giải.";

            var prizes = await _context.DanhMucGiaiThuongs
                .Where(p => p.ContestId == contestId)
                .OrderBy(p => p.PrizeId)
                .ToListAsync();

            var rankings = await GetContestResultsAsync(contestId);

            // BẪY LOGIC MỚI: Chỉ lấy những bài ĐỦ 3 GIÁM KHẢO TRỞ LÊN
            var eligibleWinners = rankings
                .Where(r => r.AverageScore > 0 && r.TotalEvaluations >= MIN_EXAMINERS)
                .ToList();

            if (!eligibleWinners.Any())
                return $"Không có bài nộp nào đủ điều kiện (cần ít nhất {MIN_EXAMINERS} giám khảo chấm).";

            int awardCount = Math.Min(prizes.Count, eligibleWinners.Count);

            for (int i = 0; i < awardCount; i++)
            {
                _context.GiaiThuongHocViens.Add(new GiaiThuongHocVien
                {
                    PrizeId = prizes[i].PrizeId,
                    StudentId = eligibleWinners[i].StudentId,
                    AwardDate = DateTime.Now
                });
            }

            await _context.SaveChangesAsync();
            return null;
        }
    }
}