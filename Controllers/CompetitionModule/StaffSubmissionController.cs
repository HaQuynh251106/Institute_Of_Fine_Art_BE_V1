using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.CompetitionModule
{
    [Route("api/staff/submissions")]
    [ApiController]
    [Authorize(Roles = "Staff,Manager")]

    public class StaffSubmissionController : ControllerBase
    {
        private readonly ISubmissionRepository _repo;

        public StaffSubmissionController(ISubmissionRepository repo)
        {
            _repo = repo;
        }

        // Lấy danh sách bài nộp của một cuộc thi cụ thể
        [HttpGet("contest/{contestId}")]
        public async Task<IActionResult> GetSubmissionsByContest(int contestId)
        {
            var data = await _repo.GetSubmissionsByContestIdAsync(contestId);

            if (data == null || !data.Any())
            {
                return Ok(new { message = "No students have submitted entries for this competition yet." });
            }

            return Ok(data);
        }
    }
}