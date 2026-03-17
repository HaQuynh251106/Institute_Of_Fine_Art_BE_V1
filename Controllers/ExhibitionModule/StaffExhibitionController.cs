using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.ExhibitionModule
{
    [Route("api/staff/exhibitions")]
    [ApiController]
    // 🛑 Mở cửa cho cả Manager (3), Staff (2) và Admin (4). Bắt cả chữ lẫn số!
    [Authorize(Roles = "Manager,3,Staff,2,Administrator,4")]
    public class StaffExhibitionController : ControllerBase
    {
        private readonly IExhibitionRepository _repo;

        public StaffExhibitionController(IExhibitionRepository repo)
        {
            _repo = repo;
        }

        // 1. LẤY DANH SÁCH TRIỂN LÃM ĐỂ HIỂN THỊ LÊN BẢNG
        [HttpGet]
        public async Task<IActionResult> GetAllExhibitions()
        {
            try
            {
                var data = await _repo.GetAllExhibitionsAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi load danh sách triển lãm: " + ex.Message });
            }
        }

        // 2. LẤY DANH SÁCH TRANH TRONG 1 TRIỂN LÃM
        [HttpGet("{exhibitionId}/artworks")]
        public async Task<IActionResult> GetArtworksByExhibition(int exhibitionId)
        {
            try
            {
                var data = await _repo.GetArtworksByExhibitionIdAsync(exhibitionId);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi load danh sách tranh: " + ex.Message });
            }
        }

        // 3. LẤY TOP 10 TRANH XUẤT SẮC NHẤT
        [HttpGet("top-artworks")]
        public async Task<IActionResult> GetTopArtworks()
        {
            try
            {
                // Gọi sang hàm Repository của mày
                var data = await _repo.GetTop10BestArtworksAsync();

                // Nếu rỗng thì trả về mảng rỗng thay vì lỗi
                if (data == null) return Ok(new List<ExhibitionArtworkDTO>());

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi lấy danh sách tác phẩm: " + ex.Message });
            }
        }

        // 4. TẠO MỚI TRIỂN LÃM
        [HttpPost]
        public async Task<IActionResult> CreateExhibition([FromBody] ExhibitionCreateDTO dto)
        {
            if (dto.EndDate < dto.StartDate)
            {
                return BadRequest(new { message = "The end date must not be earlier than the start date." });
            }

            var newExhibition = new TrienLam
            {
                ExhibitionName = dto.ExhibitionName,
                Description = dto.Description,
                Location = dto.Location,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate
            };

            await _repo.CreateExhibitionAsync(newExhibition);
            return Ok(new { message = "Make the exhibition a success!", exhibitionId = newExhibition.ExhibitionId });
        }

        // 5. CẬP NHẬT TRIỂN LÃM
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExhibition(int id, [FromBody] ExhibitionCreateDTO dto)
        {
            var existingExhibition = await _repo.GetExhibitionByIdAsync(id);
            if (existingExhibition == null) return NotFound(new { message = "No exhibition found." });

            if (dto.EndDate < dto.StartDate)
            {
                return BadRequest(new { message = "The end date must not be earlier than the start date." });
            }

            existingExhibition.ExhibitionName = dto.ExhibitionName;
            existingExhibition.Description = dto.Description;
            existingExhibition.Location = dto.Location;
            existingExhibition.StartDate = dto.StartDate;
            existingExhibition.EndDate = dto.EndDate;

            await _repo.UpdateExhibitionAsync(existingExhibition);
            return Ok(new { message = "Exhibition update successful!" });
        }

        // 6. XÓA TRIỂN LÃM
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExhibition(int id)
        {
            var errorMessage = await _repo.DeleteExhibitionAsync(id);
            if (errorMessage != null)
            {
                return BadRequest(new { message = errorMessage });
            }

            return Ok(new { message = "Exhibition removed successfully!" });
        }

        // 7. API ĐƯA TRANH LÊN KỆ TRƯNG BÀY
        [HttpPost("artworks")]
        public async Task<IActionResult> AddArtworkToExhibition([FromBody] ExhibitionArtworkCreateDTO dto)
        {
            if (dto.Price <= 0)
            {
                return BadRequest(new { message = "The selling price must be greater than 0." });
            }

            var errorMessage = await _repo.AddArtworkToExhibitionAsync(dto);

            if (errorMessage != null)
            {
                return BadRequest(new { message = errorMessage });
            }

            return Ok(new { message = "The artwork has been successfully placed on display!" });
        }

        // 8. API GỠ TÁC PHẨM KHỎI KỆ TRƯNG BÀY
        [HttpDelete("artworks/{exhibitionSubmissionId}")]
        public async Task<IActionResult> RemoveArtwork(int exhibitionSubmissionId)
        {
            var errorMessage = await _repo.RemoveArtworkFromExhibitionAsync(exhibitionSubmissionId);

            if (errorMessage != null)
            {
                return BadRequest(new { message = errorMessage });
            }

            return Ok(new { message = "The artwork has been successfully removed from the exhibition!" });
        }
    }
}