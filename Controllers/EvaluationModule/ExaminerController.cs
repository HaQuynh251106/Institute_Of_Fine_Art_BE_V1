using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Institute_Of_Fine_Art_BE.Repositories.EvaluationRepo;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Institute_Of_Fine_Art_BE.Controllers.EvaluationModule
{
    [Route("api/examiner")]
    [ApiController]
    [Authorize(Roles = "Staff,Manager")]
 
    public class ExaminerController : ControllerBase
    {
        private readonly IEvaluationRepository _repo;
        private readonly IUserRepository _userRepo;
        private readonly ICompetitionRepository _compRepo;

        public ExaminerController(IEvaluationRepository repo, IUserRepository userRepo, ICompetitionRepository compRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
            _compRepo = compRepo;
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
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> SubmitEvaluation([FromBody] EvaluationCreateDTO dto)
        {
            // Lấy StaffId chuẩn từ Token (bảo mật tuyệt đối, đéo cần React gửi lên)
            var currentStaffId = await GetCurrentExaminerIdAsync();
            var contest = await _compRepo.GetCompetitionByIdAsync(dto.ContestId);

            // 2. Kiểm tra nếu cuộc thi đã kết thúc
            if (contest != null && contest.EndDate < DateTime.Now)
            {
                return BadRequest(new { message = "Competition has ended. Evaluations cannot be modified!" });
            }
            if (currentStaffId == null)
                return Unauthorized("The identity of the judge is unknown.");

            // 🛑 SỬA CHỖ NÀY: Gán vào biến StaffId để thằng Repository nó nhận diện được!
            dto.StaffId = currentStaffId.Value;

            // Kiểm tra điểm số
            if (dto.Score < 0 || dto.Score > 10) // Lưu ý: Nếu thang điểm 10 thì sửa lại 100 thành 10 nhé
            {
                return BadRequest(new { message = "The score must be between 0 and 10." });
            }

            // Đẩy xuống Repo xử lý
            var errorMessage = await _repo.SubmitEvaluationAsync(dto);

            if (errorMessage != null)
            {
                return BadRequest(new { message = errorMessage });
            }

            return Ok(new { message = "Score sheet saved successfully!" });
        }
    }
}