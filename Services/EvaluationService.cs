using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Services
{
    public class EvaluationService : IEvaluationService
    {
        private readonly AppDbContext _context;

        public EvaluationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> SubmitEvaluation(EvaluationRequest request)
        {
            var danhGia = new DanhGia
            {
                SubmissionId = request.SubmissionId,
                StaffId = request.StaffId,
                BestPoint = request.BestPoint,
                GoodPoint = request.GoodPoint,
                PositivePoint = request.PositivePoint,
                NegativePoint = request.NegativePoint,
                Comment = request.Comment,
                CreatedAt = DateTime.Now
            };

            _context.DanhGias.Add(danhGia);
            await _context.SaveChangesAsync();

            return "Chấm điểm thành công";
        }
    }
}