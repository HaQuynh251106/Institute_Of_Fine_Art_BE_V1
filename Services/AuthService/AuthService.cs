using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;

namespace Institute_Of_Fine_Art_BE.Services.AuthService
{

    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IConfiguration _config;

        public AuthService(IUserRepository userRepo, IConfiguration config)
        {
            _userRepo = userRepo;
            _config = config;
        }

        public async Task<string?> AuthenticateAsync(string username, string password)
        {
            var account = await _userRepo.GetAccountByUsernameAsync(username);

            // So sánh mật khẩu (Trong thực tế nên dùng BCrypt để Verify thay vì so sánh chuỗi trực tiếp)
            if (account == null || account.PasswordHash != password)
            {
                return null;
            }

            // Tạo danh sách Claims (thông tin nhét vào Token)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.UserId.ToString()),
                new Claim(ClaimTypes.Name, account.Username),
                new Claim(ClaimTypes.Role, account.Role.RoleName) // Quyết định quyền hạn ở đây
            };

            // Lấy Secret Key từ appsettings.json
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Cấu hình Token
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(2), // Token sống 2 tiếng
                Issuer = _config["Jwt:Issuer"],
                Audience = _config["Jwt:Audience"],
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}