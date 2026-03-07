using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;

namespace Institute_Of_Fine_Art_BE.Controllers.UserModule
{
    [Route("api/staff/users")]
    [ApiController]
    [Authorize(Roles = "Staff,Administrator")]
    public class StaffUserController : ControllerBase
    {
        private readonly IUserRepository _userRepo;

        public StaffUserController(IUserRepository userRepo) => _userRepo = userRepo;

        [HttpGet("students")] // Map thành: /api/staff/users/students
        public async Task<IActionResult> GetStudentsForGrading()
        {
            // Staff chỉ cần xem danh sách sinh viên để thao tác nghiệp vụ (chấm điểm)
            var students = await _userRepo.GetAllStudentsAsync();
            return Ok(students);
        }
    }
}