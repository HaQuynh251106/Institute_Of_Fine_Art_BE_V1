using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Services.AuthService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Institute_Of_Fine_Art_BE.Controllers.UserModule
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var token = await _authService.Login(dto);

            if (token == null)
                return Unauthorized("Sai tài khoản hoặc mật khẩu");

            return Ok(new { Token = token });
        }
        [HttpGet("me")]
        [Authorize] // Yêu cầu phải có Token hợp lệ
        public async Task<IActionResult> GetProfile()
        {
            // Trích xuất Username từ Token đang gửi lên
            var username = User.FindFirst(ClaimTypes.Name)?.Value;

            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized("Token không hợp lệ.");
            }

            var profile = await _authService.GetProfileAsync(username);

            if (profile == null)
            {
                return NotFound("Không tìm thấy thông tin người dùng.");
            }

            return Ok(profile);
        }
    }
}