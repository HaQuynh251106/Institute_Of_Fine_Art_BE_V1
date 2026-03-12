using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;

namespace Institute_Of_Fine_Art_BE.Controllers.UserModule
{
    [Route("api/admin/students")] // Route chuẩn theo mô tả file số 3
    [ApiController]
    [Authorize(Roles = "Administrator")] // Chặn cổng: Chỉ Admin mới có quyền gọi API này
    public class AdminUserController : ControllerBase
    {
        private readonly IUserRepository _userRepo;

        public AdminUserController(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        [HttpPost]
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
        // GET: api/admin/students
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _userRepo.GetAllStudentsAsync();
            return Ok(students);
        }

        // PUT: api/admin/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] UpdateStudentDto request)
        {
            var success = await _userRepo.UpdateStudentAsync(id, request);
            if (!success)
            {
                return NotFound(new { message = "No students were found to update." });
            }
            return Ok(new { message = "Updated successfully!" });
        }

        // DELETE: api/admin/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var success = await _userRepo.DeactivateStudentAsync(id);
            if (!success)
            {
                return NotFound(new { message = "No student found." });
            }
            return Ok(new { message = "Student account has been disabled.." });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var student = await _userRepo.GetStudentByIdAsync(id);
            if (student == null) return NotFound(new { message = "No student found.." });
            return Ok(student);
        }
    }
}