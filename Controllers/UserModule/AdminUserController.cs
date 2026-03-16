using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;

namespace Institute_Of_Fine_Art_BE.Controllers.UserModule
{
    [Route("api/admin/students")]
    [ApiController]
    // 1. Mở cửa chung: Cho phép cả Admin và Manager bước vào tòa nhà này
    [Authorize(Roles = "Administrator,Manager,Staff")]
    public class AdminUserController : ControllerBase
    {
        private readonly IUserRepository _userRepo;

        public AdminUserController(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        // ==========================================
        // QUYỀN VIEW: CẢ ADMIN VÀ MANAGER ĐỀU XEM ĐƯỢC
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _userRepo.GetAllStudentsAsync();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _userRepo.GetStudentByIdAsync(id);
            if (student == null) return NotFound(new { message = "No student found.." });
            return Ok(student);
        }

        // ==========================================
        // QUYỀN ACTION: KHÓA CHẶT, CHỈ ADMIN MỚI ĐƯỢC LÀM
        // ==========================================

        [HttpPost]
        [Authorize(Roles = "Administrator")] // 🛑 Ổ KHÓA CHỐNG MANAGER
        public async Task<IActionResult> CreateStudent([FromBody] CreateStudentDto request)
        {
            try
            {
                var result = await _userRepo.CreateStudentAsync(request);
                return Ok(new { message = "Student account created successfully!", userId = result.UserId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrator")] // 🛑 Ổ KHÓA CHỐNG MANAGER
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentDto request)
        {
            var success = await _userRepo.UpdateStudentAsync(id, request);
            if (!success) return NotFound(new { message = "No students were found to update." });
            return Ok(new { message = "Updated successfully!" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrator")] // 🛑 Ổ KHÓA CHỐNG MANAGER
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var success = await _userRepo.DeactivateStudentAsync(id);
            if (!success) return NotFound(new { message = "No student found." });
            return Ok(new { message = "Student account has been disabled.." });
        }
    }
}