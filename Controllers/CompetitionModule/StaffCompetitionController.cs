using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.CompetitionModule
{
    [Route("api/staff/competitions")]
    [ApiController]
    public class StaffCompetitionController : ControllerBase
    {
        private readonly ICompetitionRepository _repo;

        public StaffCompetitionController(ICompetitionRepository repo)
        {
            _repo = repo;
        }

        // 1. API Lấy toàn bộ danh sách cuộc thi
        [HttpGet]
        public async Task<IActionResult> GetAllCompetitions()
        {
            var data = await _repo.GetAllCompetitionsAsync();
            return Ok(data);
        }

        // 2. API Tạo cuộc thi mới
        [HttpPost]
        public async Task<IActionResult> CreateCompetition([FromBody] CompetitionCreateDTO dto)
        {
            // Kiểm tra logic thời gian cơ bản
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
            };

            var result = await _repo.CreateCompetitionAsync(newContest);

            return Ok(new { message = "Tạo cuộc thi thành công!", contestId = result.ContestId });
        }

        // 3. API Sửa thông tin cuộc thi
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompetition(int id, [FromBody] CompetitionCreateDTO dto)
        {
            var existingContest = await _repo.GetCompetitionByIdAsync(id);
            if (existingContest == null) return NotFound("Không tìm thấy cuộc thi.");

            if (dto.EndDate <= dto.StartDate)
            {
                return BadRequest("Ngày kết thúc phải lớn hơn ngày bắt đầu.");
            }

            // Cập nhật các trường
            existingContest.ContestName = dto.ContestName;
            existingContest.Description = dto.Description;
            existingContest.StartDate = dto.StartDate;
            existingContest.EndDate = dto.EndDate;
            existingContest.Conditions = dto.Conditions;
            existingContest.PrizeDescription = dto.PrizeDescription;

            await _repo.UpdateCompetitionAsync(existingContest);

            return Ok(new { message = "Cập nhật cuộc thi thành công!" });
        }

        // 4. API Xóa cuộc thi (Có bẫy phòng thủ)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompetition(int id)
        {
            var existingContest = await _repo.GetCompetitionByIdAsync(id);
            if (existingContest == null) return NotFound("Không tìm thấy cuộc thi.");

            // LỚP PHÒNG THỦ KHÓA NGOẠI:
            // Kiểm tra xem danh sách BaiNops của cuộc thi này có dữ liệu không
            if (existingContest.BaiNops != null && existingContest.BaiNops.Any())
            {
                return BadRequest("Không thể xóa! Cuộc thi này đã có sinh viên nộp bài dự thi.");
            }

            await _repo.DeleteCompetitionAsync(existingContest);

            return Ok(new { message = "Xóa cuộc thi thành công!" });
        }
    }
}