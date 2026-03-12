using Institute_Of_Fine_Art_BE.Repositories.EvaluationRepo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.EvaluationModule
{
    [Route("api/manager/evaluations")]
    [ApiController]
    [Authorize(Roles = "Manager")]

    public class ManagerEvaluationController : ControllerBase
    {
        private readonly IEvaluationRepository _repo;

        public ManagerEvaluationController(IEvaluationRepository repo)
        {
            _repo = repo;
        }

        // API GET: Xem bảng xếp hạng của một cuộc thi
        [HttpGet("contests/{contestId}/results")]
        public async Task<IActionResult> GetContestRanking(int contestId)
        {
            var ranking = await _repo.GetContestResultsAsync(contestId);

            if (ranking == null || !ranking.Any())
            {
                return Ok(new { message = "This contest has not yet received any submissions or been judged." });
            }

            return Ok(ranking);
        }
        // API POST: Chốt sổ và tự động trao giải cho cuộc thi
        [HttpPost("contests/{contestId}/award-prizes")]
        public async Task<IActionResult> AutoAwardPrizes(int contestId)
        {
            var errorMessage = await _repo.AwardPrizesAsync(contestId);

            if (errorMessage != null)
            {
                return BadRequest(new { message = errorMessage });
            }

            return Ok(new { message = "Congratulations! The system has successfully awarded prizes to the most outstanding students." });
        }
    }
}