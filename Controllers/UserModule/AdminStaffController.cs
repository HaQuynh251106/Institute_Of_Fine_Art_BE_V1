using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;

namespace Institute_Of_Fine_Art_BE.Controllers.UserModule
{
    [Route("api/admin/staffs")]
    [ApiController]
    [Authorize(Roles = "Administrator, Manager")]
    public class AdminStaffController : ControllerBase
    {
        private readonly IUserRepository _userRepo;

        public AdminStaffController(IUserRepository userRepo) => _userRepo = userRepo;

        [HttpGet]
        public async Task<IActionResult> GetAllStaffs() => Ok(await _userRepo.GetAllStaffsAsync());

        [HttpPost]
        public async Task<IActionResult> CreateStaff([FromBody] CreateStaffDto request)
        {
            try
            {
                var result = await _userRepo.CreateStaffAsync(request);
                return Ok(new { message = "Tạo tài khoản Staff thành công!", userId = result.UserId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStaff(int id, [FromBody] UpdateStaffDto request)
        {
            if (await _userRepo.UpdateStaffAsync(id, request)) return Ok(new { message = "Cập nhật thành công!" });
            return NotFound(new { message = "Không tìm thấy Staff." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStaff(int id)
        {
            if (await _userRepo.DeactivateStaffAsync(id)) return Ok(new { message = "Đã vô hiệu hóa Staff." });
            return NotFound(new { message = "Không tìm thấy Staff." });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStaffById(int id)
        {
            var staff = await _userRepo.GetStaffByIdAsync(id);
            if (staff == null) return NotFound(new { message = "Không tìm thấy nhân viên." });
            return Ok(staff);
        }
    }
}