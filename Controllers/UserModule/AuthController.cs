using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.Services.AuthService;
using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;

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
    }
}