using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;

namespace Institute_Of_Fine_Art_BE.Controllers.UserModule
{
    [Route("api/manager/users")]
    [ApiController]
    [Authorize(Roles = "Manager,Administrator")] // Manager hoặc Admin đều xem được
    public class ManagerUserController : ControllerBase
    {
        private readonly IUserRepository _userRepo;

        public ManagerUserController(IUserRepository userRepo) => _userRepo = userRepo;

        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            // Tận dụng lại 2 hàm đã viết để gom data
            var students = await _userRepo.GetAllStudentsAsync();
            var staffs = await _userRepo.GetAllStaffsAsync();

            return Ok(new { Students = students, Staffs = staffs });
        }
    }
}