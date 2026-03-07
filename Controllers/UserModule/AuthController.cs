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
            var token = await _authService.AuthenticateAsync(request.Username, request.Password);

            if (token == null)
            {
                return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu!" });
            }

            return Ok(new LoginResponseDto
            {
                Token = token,
                Role = "Student" // Trong đồ án thực tế bạn parse Role từ DB ra nhé
            });
        }

        [HttpPut("reset-password")]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> ResetPassword([FromBody] ChangePasswordRequestDto request)
        {
            // 3. Giờ thì biến _userRepo đã sẵn sàng để gọi hàm ChangePasswordAsync
            var success = await _userRepo.ChangePasswordAsync(request.UserId, request.NewPassword);

            if (!success) return NotFound(new { message = "Không tìm thấy tài khoản." });

            return Ok(new { message = "Đã đặt lại mật khẩu thành công!" });
        }
    }
}