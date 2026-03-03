using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Microsoft.AspNetCore.Authorization; // Bổ sung thư viện
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.CompetitionModule
{
    [Route("api/staff/competitions")]
    [ApiController]
    // BẢO MẬT: Chấp nhận cả Staff và Manager (hoặc Admin) thao tác
    [Authorize(Roles = "Staff,Manager,Admin")]
    public class StaffCompetitionController : ControllerBase
    {
        private readonly ICompetitionRepository _repo;

        public StaffCompetitionController(ICompetitionRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCompetitions()
        {
            var data = await _repo.GetAllCompetitionsAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCompetition([FromBody] CompetitionCreateDTO dto)
        {
            if (dto.EndDate <= dto.StartDate)
            {
                return BadRequest("Ngày kết thúc phải lớn hơn ngày bắt đầu.");
            }

            var newContest = new CuocThi
            {
                ContestName = dto.ContestName,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Conditions = dto.Conditions,
                PrizeDescription = dto.PrizeDescription
                // Gợi ý: Nếu bảng CuocThi có cột "CreatedBy", bạn có thể gọi hàm GetCurrentStaffIdAsync() 
                // giống hệt bên ExaminerController để lưu lại ai là người tạo cuộc thi này.
            };

            var result = await _repo.CreateCompetitionAsync(newContest);
            return Ok(new { message = "Tạo cuộc thi thành công!", contestId = result.ContestId });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompetition(int id, [FromBody] CompetitionCreateDTO dto)
        {
            var existingContest = await _repo.GetCompetitionByIdAsync(id);
            if (existingContest == null) return NotFound("Không tìm thấy cuộc thi.");

            if (dto.EndDate <= dto.StartDate)
            {
                return BadRequest("Ngày kết thúc phải lớn hơn ngày bắt đầu.");
            }

            existingContest.ContestName = dto.ContestName;
            existingContest.Description = dto.Description;
            existingContest.StartDate = dto.StartDate;
            existingContest.EndDate = dto.EndDate;
            existingContest.Conditions = dto.Conditions;
            existingContest.PrizeDescription = dto.PrizeDescription;

            await _repo.UpdateCompetitionAsync(existingContest);
            return Ok(new { message = "Cập nhật cuộc thi thành công!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompetition(int id)
        {
            var existingContest = await _repo.GetCompetitionByIdAsync(id);
            if (existingContest == null) return NotFound("Không tìm thấy cuộc thi.");

            if (existingContest.BaiNops != null && existingContest.BaiNops.Any())
            {
                return BadRequest("Không thể xóa! Cuộc thi này đã có sinh viên nộp bài dự thi.");
            }

            await _repo.DeleteCompetitionAsync(existingContest);
            return Ok(new { message = "Xóa cuộc thi thành công!" });
        }
    }
}