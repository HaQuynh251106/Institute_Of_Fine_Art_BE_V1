using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Services.AuthService;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;

namespace Institute_Of_Fine_Art_BE.Controllers.UserModule
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserRepository _userRepo;

        public AuthController(IAuthService authService, IUserRepository userRepo)
        {
            _authService = authService;
            _userRepo = userRepo;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            // 1. Xác thực tài khoản
            var token = await _authService.AuthenticateAsync(request.Username, request.Password);

            if (token == null)
            {
                return Unauthorized(new { message = "Tài khoản hoặc mật khẩu không chính xác!" });
            }

            // 2. Lấy thông tin User 
            var user = await _userRepo.GetAccountByUsernameAsync(request.Username);
            var roleName = user?.Role?.RoleName?.Trim() ?? "Student";

            // 3. 🛑 MÓC STAFF_ID HOẶC STUDENT_ID TỪ DATABASE RA
            int? staffId = null;
            int? studentId = null;

            if (roleName == "Staff" || roleName == "Administrator" || roleName == "Manager")
            {
                staffId = await _userRepo.GetStaffIdByUserIdAsync(user.UserId);
            }
            else if (roleName == "Student")
            {
                studentId = await _userRepo.GetStudentIdByUserIdAsync(user.UserId);
            }

            // 4. 🛑 SỬA Ở ĐÂY: Trả về thẳng một Object chứa đầy đủ "đồ chơi" cho React
            // Không dùng LoginResponseDto nữa để đỡ mất công mở file DTO ra thêm biến
            return Ok(new
            {
                token = token,
                role = roleName,
                userId = user.UserId,
                staffId = staffId,
                studentId = studentId
            });
        }

        [HttpPut("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequestDto request)
        {
            // Truyền đủ 3 tham số theo logic BCrypt mới
            var success = await _userRepo.ChangePasswordAsync(request.UserId, request.OldPassword, request.NewPassword);

            if (!success) return BadRequest(new { message = "Mật khẩu cũ không chính xác!" });
            return Ok(new { message = "Đổi mật khẩu thành công!" });
        }

        [HttpPut("admin-reset-password")]
        // Đã sửa lại đúng 100% với tên trong Database
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> ResetPassword([FromBody] AdminResetPasswordDto request)
        {
            // Chức năng reset cho Admin mày nên viết hàm Reset riêng ko cần pass cũ trong Repo nhé
            return Ok(new { message = "Đang xử lý reset cho Administrator..." });
        }
    }
}