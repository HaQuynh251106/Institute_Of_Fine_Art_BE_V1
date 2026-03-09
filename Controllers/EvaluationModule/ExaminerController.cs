using System.Security.Claims;
using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.Repositories.EvaluationRepo;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.EvaluationModule
{
    [Route("api/examiner")]
    [ApiController]
    [Authorize(Roles = "Staff")]
 
    public class ExaminerController : ControllerBase
    {
        private readonly IEvaluationRepository _repo;
        private readonly IUserRepository _userRepo; 

        public ExaminerController(IEvaluationRepository repo, IUserRepository userRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
        }

        // ĐÃ SỬA: Lấy UserId từ Token, sau đó gọi Repo tìm StaffId
        private async Task<int?> GetCurrentExaminerIdAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return null;
            }

            return await _userRepo.GetStaffIdByUserIdAsync(userId);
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
            // Lấy StaffId chuẩn từ Token (bảo mật tuyệt đối, đéo cần React gửi lên)
            var currentStaffId = await GetCurrentExaminerIdAsync();
            if (currentStaffId == null)
                return Unauthorized("Không xác định được danh tính giám khảo.");

            // 🛑 SỬA CHỖ NÀY: Gán vào biến StaffId để thằng Repository nó nhận diện được!
            dto.StaffId = currentStaffId.Value;

            // Kiểm tra điểm số
            if (dto.Score < 0 || dto.Score > 10) // Lưu ý: Nếu thang điểm 10 thì sửa lại 100 thành 10 nhé
            {
                return BadRequest(new { message = "Điểm số phải nằm trong khoảng từ 0 đến 10." });
            }

            // Đẩy xuống Repo xử lý
            var errorMessage = await _repo.SubmitEvaluationAsync(dto);

            if (errorMessage != null)
            {
                return BadRequest(new { message = errorMessage });
            }

            return Ok(new { message = "Đã lưu bảng chấm điểm thành công!" });
        }
    }
}