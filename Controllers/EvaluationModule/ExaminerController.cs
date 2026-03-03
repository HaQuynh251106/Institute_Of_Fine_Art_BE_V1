using System.Security.Claims;
using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.Repositories.EvaluationRepo;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo; // Bổ sung thư viện
using Microsoft.AspNetCore.Authorization; // Bổ sung thư viện
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.EvaluationModule
{
    [Route("api/examiner")]
    [ApiController]
    [Authorize(Roles = "Examiner")] // BẢO MẬT: Chỉ có Giám khảo mới được vào đây
    public class ExaminerController : ControllerBase
    {
        private readonly IEvaluationRepository _repo;
        private readonly IUserRepository _userRepo; // Tiêm thêm UserRepository

        public ExaminerController(IEvaluationRepository repo, IUserRepository userRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
        }

        // HÀM HỖ TRỢ: Lấy ID của Giám khảo (Nhân viên) đang đăng nhập
        private async Task<int?> GetCurrentExaminerIdAsync()
        {
            var email = User.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(email)) return null;

            var staff = await _userRepo.GetStaffByEmailAsync(email);
            return staff?.StaffId; // Sửa 'NhanVienId' theo đúng tên cột trong Models của bạn
        }

        [HttpGet("contests/{contestId}/submissions")]
        public async Task<IActionResult> GetSubmissions(int contestId)
        {
            var data = await _repo.GetSubmissionsByContestAsync(contestId);
            return Ok(data);
        }

        [HttpPost("evaluations")]
        public async Task<IActionResult> SubmitEvaluation([FromBody] EvaluationCreateDTO dto)
        {
            var examinerId = await GetCurrentExaminerIdAsync();
            if (examinerId == null)
                return Unauthorized("Không xác định được danh tính giám khảo.");

            // Tự động gán ID của giám khảo đang đăng nhập vào DTO
            // YÊU CẦU: Trong EvaluationCreateDTO của bạn phải có thuộc tính ExaminerId
            dto.ExaminerId = examinerId.Value;

            if (dto.Score < 0 || dto.Score > 100)
            {
                return BadRequest(new { message = "Điểm số phải nằm trong khoảng từ 0 đến 100." });
            }

            var errorMessage = await _repo.SubmitEvaluationAsync(dto);

            if (errorMessage != null)
            {
                return BadRequest(new { message = errorMessage });
            }

            return Ok(new { message = "Đã lưu bảng chấm điểm thành công!" });
        }
    }
}