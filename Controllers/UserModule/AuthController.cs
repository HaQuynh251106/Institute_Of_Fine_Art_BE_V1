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
            // 1. Xác thực tài khoản (Lưu ý: AuthService phải dùng BCrypt.Verify bên trong)
            var token = await _authService.AuthenticateAsync(request.Username, request.Password);

            if (token == null)
            {
                return Unauthorized(new { message = "Tài khoản hoặc mật khẩu không chính xác!" });
            }

            // 2. Lấy thông tin User để lấy đúng Role thực tế trong DB
            var user = await _userRepo.GetAccountByUsernameAsync(request.Username);

            return Ok(new LoginResponseDto
            {
                Token = token,
                // Trả về RoleName (Admin/Manager/Staff/Student) thay vì fix cứng
                Role = user?.Role?.RoleName ?? "Student"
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
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ResetPassword([FromBody] AdminResetPasswordDto request)
        {
            // Chức năng reset cho Admin mày nên viết hàm Reset riêng ko cần pass cũ trong Repo nhé
            return Ok(new { message = "Đang xử lý reset cho Admin..." });
        }
    }
}