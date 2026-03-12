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

        // 1. Lấy danh sách triển lãm đang hoặc sắp diễn ra
        // GET /api/public/exhibitions
        [HttpGet]
        public async Task<IActionResult> GetExhibitions()
        {
            var data = await _repo.GetActiveExhibitionsAsync(); //
            return Ok(data);
        }

        // 2. Lấy danh sách tranh trong một triển lãm cụ thể
        // GET /api/public/exhibitions/{id}/artworks
        [HttpGet("{id}/artworks")]
        public async Task<IActionResult> GetArtworksInExhibition(int id)
        {
            var artworks = await _repo.GetArtworksByExhibitionIdAsync(id); //

            // Nếu không có tranh thì trả về mảng rỗng [] thay vì object message 
            // để React map() không bị lỗi
            if (artworks == null || !artworks.Any())
            {
                return Ok(new List<object>());
            }

            return Ok(artworks);
        }

        // 3. 🛑 ENDPOINT MỚI: Lấy Top 10 tác phẩm xuất sắc nhất (Mark = "Best")
        // GET /api/public/exhibitions/top-artworks
        [HttpGet("top-artworks")]
        public async Task<IActionResult> GetTopArtworks()
        {
            // Mày nhớ thêm hàm này vào IExhibitionRepository như tao dặn lúc nãy nhé
            var topData = await _repo.GetTop10BestArtworksAsync();

            if (topData == null || !topData.Any())
            {
                return Ok(new List<object>());
            }

            return Ok(topData);
        }
        [HttpGet("artwork/{id}")]
        public async Task<IActionResult> GetArtworkDetail(int id)
        {
            var artwork = await _repo.GetArtworkDetailAsync(id);

            if (artwork == null)
            {
                return NotFound(new { message = "This work could not be found." });
            }
            return Ok(artwork);
        }
    }
}