using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.ExhibitionModule
{
    [Route("api/public/exhibitions")]
    [ApiController]
    public class PublicExhibitionController : ControllerBase
    {
        private readonly IExhibitionRepository _repo;

        public PublicExhibitionController(IExhibitionRepository repo)
        {
            _repo = repo;
        }

        // GET /api/public/exhibitions
        [HttpGet]
        public async Task<IActionResult> GetExhibitions()
        {
            var data = await _repo.GetActiveExhibitionsAsync();
            return Ok(data);
        }

        // GET /api/public/exhibitions/{id}/artworks
        [HttpGet("{id}/artworks")]
        public async Task<IActionResult> GetArtworksInExhibition(int id)
        {
            var artworks = await _repo.GetArtworksByExhibitionIdAsync(id);

            if (artworks == null || !artworks.Any())
            {
                return Ok(new { message = "Triển lãm này hiện chưa có tác phẩm nào." });
            }

            return Ok(artworks);
        }
    }
}