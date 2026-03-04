
﻿using Institute_Of_Fine_Art_BE.Models;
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
        public async Task<IEnumerable<ContestResultDTO>> GetContestResultsAsync(int contestId)
        {
            // Bước 1: Lấy dữ liệu và tính toán điểm trung bình từ Database
            var results = await _context.BaiNops
                .Where(b => b.ContestId == contestId)
                .Include(b => b.DanhGia) // Móc sang bảng Đánh Giá để lấy điểm
                .Include(b => b.Student) // Móc sang bảng Học Viên để lấy tên
                .Select(b => new ContestResultDTO
                {
                    StudentId = b.StudentId,
                    SubmissionId = b.SubmissionId,
                    StudentName = b.Student.FullName,
                    ImagePath = b.ImagePath,

                    // Đếm xem có bao nhiêu giám khảo đã chấm bài này
                    TotalEvaluations = b.DanhGia.Count(),

                    // Tính trung bình cộng (Nếu có người chấm thì tính Average, chưa ai chấm thì gán = 0)
                    AverageScore = b.DanhGia.Any() ? b.DanhGia.Average(d => d.Score ?? 0) : 0
                })
                .OrderByDescending(r => r.AverageScore) // Sắp xếp điểm từ cao xuống thấp
                .ToListAsync();

            // Bước 2: Gắn thứ hạng (Rank) vào bộ nhớ RAM
            // Vì kết quả đã được sắp xếp giảm dần ở trên, ta chỉ cần chạy vòng lặp đánh số từ 1 trở đi
            int currentRank = 1;
            foreach (var item in results)
            {
                item.Rank = currentRank++;
            }

            return results;
        }
        public async Task<string?> AwardPrizesAsync(int contestId)
        {
            // 1. BẪY PHÒNG THỦ: Kiểm tra xem cuộc thi này đã từng trao giải chưa?
            var alreadyAwarded = await _context.GiaiThuongHocViens
                .Include(g => g.Prize)
                .AnyAsync(g => g.Prize.ContestId == contestId);

            if (alreadyAwarded) return "Cuộc thi này đã được trao giải. Không thể trao giải lại.";

            // 2. Lấy danh sách các giải thưởng của cuộc thi này (VD: Giải Nhất, Giải Nhì)
            var prizes = await _context.DanhMucGiaiThuongs
                .Where(p => p.ContestId == contestId)
                .OrderBy(p => p.PrizeId) // Sắp xếp theo ID (Mặc định ID nhỏ tạo trước là Giải cao)
                .ToListAsync();

            if (!prizes.Any()) return "Cuộc thi này chưa được cấu hình danh mục giải thưởng.";

            // 3. Lấy bảng xếp hạng hiện tại
            var rankings = await GetContestResultsAsync(contestId);

            // Chỉ lấy những bài có điểm > 0 để trao giải (tránh trao giải cho bài nộp bị 0 điểm)
            var eligibleWinners = rankings.Where(r => r.AverageScore > 0).ToList();

            if (!eligibleWinners.Any()) return "Không có bài nộp nào đủ điều kiện để trao giải.";

            // 4. THUẬT TOÁN GHÉP ĐÔI (Top 1 nhận Giải đầu tiên, Top 2 nhận Giải thứ 2...)
            int awardCount = Math.Min(prizes.Count, eligibleWinners.Count);

            for (int i = 0; i < awardCount; i++)
            {
                var newAward = new GiaiThuongHocVien
                {
                    PrizeId = prizes[i].PrizeId,
                    StudentId = eligibleWinners[i].StudentId,
                    AwardDate = DateTime.Now
                };

                _context.GiaiThuongHocViens.Add(newAward);
            }

            // 5. Lưu tất cả giải thưởng vào Database cùng 1 lúc
            await _context.SaveChangesAsync();
            return null; // Thành công
        }

    }
}