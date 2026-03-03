using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.CompetitionModule
{
    [Route("api/public/competitions")]
    [ApiController]
    public class PublicCompetitionController : ControllerBase
    {
        private readonly ICompetitionRepository _repo;

        // Tiêm Repository vào Controller
        public PublicCompetitionController(ICompetitionRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpcoming()
        {
            try
            {
                var result = await _repo.GetUpcomingCompetitionsAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Trả về mã lỗi 500 nếu có sự cố phía server
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}