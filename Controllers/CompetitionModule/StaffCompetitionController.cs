using System.Security.Claims; // Bổ sung để đọc Token
using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.CompetitionModule
{
    [Route("api/staff/competitions")]
    [ApiController]
    [Authorize(Roles = "Staff,Manager")]
    public class StaffCompetitionController : ControllerBase
    {
        private readonly ICompetitionRepository _repo;
        private readonly IUserRepository _userRepo; // Tiêm thêm UserRepository

        public StaffCompetitionController(ICompetitionRepository repo, IUserRepository userRepo)
        {
            _repo = repo;
            _userRepo = userRepo;
        }

        // BỔ SUNG: Hàm lấy ID của Staff/Manager đang đăng nhập từ Token
        private async Task<int?> GetCurrentStaffIdAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return null;
            }

            return await _userRepo.GetStaffIdByUserIdAsync(userId);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCompetitions()
        {
            var data = await _repo.GetAllCompetitionsAsync();
            return Ok(data);
        }

        [HttpPost]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> CreateCompetition([FromBody] CompetitionCreateDTO dto)
        {
            // 1. Lấy thông tin người đang tạo cuộc thi
            var staffId = await GetCurrentStaffIdAsync();
            if (staffId == null)
            {
                return Unauthorized(new { message = "The identity of the employee performing the operation is unknown." });
            }

            if (dto.EndDate <= dto.StartDate)
            {
                return BadRequest(new { message = "The end date must be later than the start date." });
            }

            var newContest = new CuocThi
            {
                ContestName = dto.ContestName,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Conditions = dto.Conditions,
                PrizeDescription = dto.PrizeDescription,
                CreatedByStaffId = staffId.Value // ĐÃ SỬA: Gắn ID người tạo vào đây
            };

            var result = await _repo.CreateCompetitionAsync(newContest);
            return Ok(new { message = "Make the contest a success!", contestId = result.ContestId });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> UpdateCompetition(int id, [FromBody] CompetitionCreateDTO dto)
        {
            var existingContest = await _repo.GetCompetitionByIdAsync(id);
            if (existingContest == null) return NotFound(new { message = "No contest found." });

            if (dto.EndDate <= dto.StartDate)
            {
                return BadRequest(new { message = "The end date must be later than the start date." });
            }

            existingContest.ContestName = dto.ContestName;
            existingContest.Description = dto.Description;
            existingContest.StartDate = dto.StartDate;
            existingContest.EndDate = dto.EndDate;
            existingContest.Conditions = dto.Conditions;
            existingContest.PrizeDescription = dto.PrizeDescription;

            await _repo.UpdateCompetitionAsync(existingContest);
            return Ok(new { message = "Contest update successful!" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> DeleteCompetition(int id)
        {
            var existingContest = await _repo.GetCompetitionByIdAsync(id);
            if (existingContest == null) return NotFound(new { message = "No contest found." });

            if (existingContest.BaiNops != null && existingContest.BaiNops.Any())
            {
                return BadRequest(new { message = "Cannot be deleted! Students have already submitted entries to this contest." });
            }

            await _repo.DeleteCompetitionAsync(existingContest);
            return Ok(new { message = "Contest deleted successfully!" });
        }
    }
}