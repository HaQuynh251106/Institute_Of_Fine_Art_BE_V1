using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.EvaluationModule
{
    [Route("api/staff/prizes")]
    [ApiController]
    [Authorize(Roles = "Staff, Administrator")]
    public class StaffAwardController : ControllerBase
    {
        private readonly IAwardRepository _repo;
        public StaffAwardController(IAwardRepository repo) { _repo = repo; }

        // GET /api/staff/prizes/awarded/{contestId}
        [HttpGet("awarded/{contestId}")]
        public async Task<IActionResult> GetAwarded(int contestId)
        {
            var data = await _repo.GetAwardedPrizesByContestAsync(contestId);
            return Ok(data);
        }

        // POST /api/staff/prizes/assign
        [HttpPost("assign")]
        public async Task<IActionResult> Assign([FromBody] dynamic data)
        {
            int studentId = (int)data.studentId;
            int prizeId = (int)data.prizeId;

            var result = await _repo.AssignPrizeAsync(studentId, prizeId);
            if (result) return Ok(new { message = "Awarded successfully!" });
            return BadRequest("Could not assign prize.");
        }

        // DELETE /api/staff/prizes/awarded/{id}
        [HttpDelete("awarded/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _repo.DeleteAwardedPrizeAsync(id);
            if (result) return Ok(new { message = "Award removed." });
            return NotFound();
        }
    }
}
