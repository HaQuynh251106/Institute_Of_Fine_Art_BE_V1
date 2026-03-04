using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.ExhibitionModule
{
    [Route("api/staff/exhibitions")]
    [ApiController]
    // Sau này ghép code với Thành viên 1, bạn sẽ mở comment dòng dưới này ra để bảo mật bằng Token
    // [Authorize(Roles = "Staff")] 
    public class StaffExhibitionController : ControllerBase
    {
        private readonly IExhibitionRepository _repo;

        public StaffExhibitionController(IExhibitionRepository repo)
        {
            _repo = repo;
        }

        // 1. TẠO MỚI TRIỂN LÃM
        [HttpPost]
        public async Task<IActionResult> CreateExhibition([FromBody] ExhibitionCreateDTO dto)
        {
            if (dto.EndDate < dto.StartDate)
            {
                return BadRequest(new { message = "Ngày kết thúc không được nhỏ hơn ngày bắt đầu." });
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
            return Ok(new { message = "Tạo triển lãm thành công!", exhibitionId = newExhibition.ExhibitionId });
        }

        // 2. CẬP NHẬT TRIỂN LÃM
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateExhibition(int id, [FromBody] ExhibitionCreateDTO dto)
        {
            var existingExhibition = await _repo.GetExhibitionByIdAsync(id);
            if (existingExhibition == null) return NotFound(new { message = "Không tìm thấy triển lãm." });

            if (dto.EndDate < dto.StartDate)
            {
                return BadRequest(new { message = "Ngày kết thúc không được nhỏ hơn ngày bắt đầu." });
            }

            existingExhibition.ExhibitionName = dto.ExhibitionName;
            existingExhibition.Description = dto.Description;
            existingExhibition.Location = dto.Location;
            existingExhibition.StartDate = dto.StartDate;
            existingExhibition.EndDate = dto.EndDate;

            await _repo.UpdateExhibitionAsync(existingExhibition);
            return Ok(new { message = "Cập nhật triển lãm thành công!" });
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

            return Ok(new { message = "Xóa triển lãm thành công!" });
        }
        // API ĐƯA TRANH LÊN KỆ TRƯNG BÀY
        [HttpPost("artworks")]
        public async Task<IActionResult> AddArtworkToExhibition([FromBody] ExhibitionArtworkCreateDTO dto)
        {
            if (dto.Price <= 0)
            {
                return BadRequest(new { message = "Giá bán phải lớn hơn 0." });
            }

            var errorMessage = await _repo.AddArtworkToExhibitionAsync(dto);

            if (errorMessage != null)
            {
                return BadRequest(new { message = errorMessage });
            }

            return Ok(new { message = "Đã đưa tác phẩm lên kệ trưng bày thành công!" });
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

            return Ok(new { message = "Đã gỡ tác phẩm khỏi triển lãm thành công!" });
        }
    }
}