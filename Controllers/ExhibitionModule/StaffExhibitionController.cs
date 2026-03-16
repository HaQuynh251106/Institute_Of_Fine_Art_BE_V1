using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.ExhibitionModule
{
    [Route("api/staff/exhibitions")]
    [ApiController]

    [Authorize(Roles = "Manager")]
    public class StaffExhibitionController : ControllerBase
    {
        private readonly IExhibitionRepository _repo;

        public StaffExhibitionController(IExhibitionRepository repo)
        {
            _repo = repo;
        }

        // BỔ SUNG LÚC 3H SÁNG: LẤY DANH SÁCH TRIỂN LÃM ĐỂ HIỂN THỊ LÊN BẢNG
        [HttpGet]
        public async Task<IActionResult> GetAllExhibitions()
        {
            try
            {
                // Gọi hàm lấy danh sách từ Repository của mày
                var data = await _repo.GetAllExhibitionsAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi load danh sách triển lãm: " + ex.Message });
            }
        }

        // 1. TẠO MỚI TRIỂN LÃM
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

        // 2. CẬP NHẬT TRIỂN LÃM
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

        // 3. XÓA TRIỂN LÃM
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
        // API ĐƯA TRANH LÊN KỆ TRƯNG BÀY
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
        // API GỠ TÁC PHẨM KHỎI KỆ TRƯNG BÀY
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