using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;
using BCrypt.Net; // Bắt buộc phải có dòng này để dùng BCrypt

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

            // Kiểm tra tài khoản có tồn tại không
            if (account == null)
            {
                return null;
            }

            // 🛑 XỬ LÝ SO SÁNH MẬT KHẨU "THÔNG MINH"
            // Dùng .Trim() để gọt sạch khoảng trắng thừa do SQL Server tự chèn vào
            string dbHash = account.PasswordHash.Trim();
            bool isPasswordValid = false;

            // Nhận diện mã BCrypt (luôn bắt đầu bằng $2a$, $2b$ hoặc $2y$)
            if (dbHash.StartsWith("$2a$") || dbHash.StartsWith("$2b$") || dbHash.StartsWith("$2y$"))
            {
                // Giải mã và so sánh bằng BCrypt
                isPasswordValid = BCrypt.Net.BCrypt.Verify(password, dbHash);
            }
            else
            {
                // So sánh chuỗi thường cho các tài khoản cũ trong SQL
                isPasswordValid = (password == dbHash);
            }

            // Sai mật khẩu thì đuổi ra
            if (!isPasswordValid)
            {
                return null;
            }

            // Tạo danh sách Claims (thông tin nhét vào Token)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, account.UserId.ToString()),
                new Claim(ClaimTypes.Name, account.Username),
                new Claim(ClaimTypes.Role, account.Role.RoleName), // Quyết định quyền hạn ở đây
                new Claim(ClaimTypes.Role, account.Role.RoleName.Trim())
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