using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Institute_Of_Fine_Art_BE.Services.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;

        public AuthService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<string?> Login(LoginDTO dto)
        {
            var user = await _repo.GetByUsernameAsync(dto.TenDangNhap);

            if (user == null)
                return null;

            

            // So sánh password bằng BCrypt
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.MatKhau, user.PasswordHash);

            if (!isPasswordValid)
                return null;

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("THIS_IS_SUPER_SECRET_KEY_FOR_JWT_2026!!"));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
        // Trong file AuthService.cs, thêm vào class AuthService:
        public async Task<object?> GetProfileAsync(string username)
        {
            // Tìm tài khoản dựa trên Username
            var user = await _repo.GetByUsernameAsync(username);
            if (user == null) return null;

            // Tùy theo Role mà lấy thông tin từ bảng tương ứng (Giả sử Role 3 là Student, còn lại là Staff/Admin)
            if (user.RoleId == 3) // Hoặc kiểm tra user.Role.RoleName == "Student"
            {
                var student = await _repo.GetStudentByEmailAsync(user.Username); // Giả sử Username là Email
                return new
                {
                    Id = student?.StudentId,
                    FullName = student?.FullName,
                    Email = student?.Email,
                    Role = "Student"
                };
            }
            else
            {
                var staff = await _repo.GetStaffByEmailAsync(user.Username); // Giả sử Username là Email
                return new
                {
                    Id = staff?.StaffId,
                    FullName = staff?.FullName,
                    Email = staff?.Email,
                    Role = user.Role?.RoleName
                };
            }
        }
    }
}