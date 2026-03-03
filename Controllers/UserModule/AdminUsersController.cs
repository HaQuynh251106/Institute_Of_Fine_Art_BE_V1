using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;
using Institute_Of_Fine_Art_BE.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Institute_Of_Fine_Art_BE.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IUserRepository _repo;
        private readonly AppDbContext _context;

        public AdminController(IUserRepository repo, AppDbContext context)
        {
            _repo = repo;
            _context = context;
        }

        // ===================== STAFF =====================

        [HttpGet("staff")]
        public async Task<IActionResult> GetAllStaff()
        {
            var staff = await _repo.GetAllStaff();
            return Ok(staff);
        }

        [HttpPost("staff")]
        public async Task<IActionResult> AddStaff([FromBody] HoSoNhanVien model)
        {
            // Lấy Role Staff từ DB
            var role = await _context.VaiTros
                .FirstOrDefaultAsync(r => r.RoleName == "Staff");

            if (role == null)
                return BadRequest("Role Staff không tồn tại");

            var tk = new TaiKhoan
            {
                Username = model.Email!,
                PasswordHash = HashPassword("123456"),
                RoleId = role.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await _repo.AddStaff(tk, model);

            return Ok("Thêm staff thành công");
        }

        [HttpDelete("staff/{id}")]
        public async Task<IActionResult> DeleteStaff(int id)
        {
            await _repo.DeleteStaff(id);
            return Ok("Xóa staff thành công");
        }

        // ===================== STUDENT =====================

        [HttpGet("students")]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _repo.GetAllStudents();
            return Ok(students);
        }

        [HttpPost("students")]
        public async Task<IActionResult> AddStudent([FromBody] HoSoHocVien model)
        {
            var role = await _context.VaiTros
                .FirstOrDefaultAsync(r => r.RoleName == "Student");

            if (role == null)
                return BadRequest("Role Student không tồn tại");

            var tk = new TaiKhoan
            {
                Username = model.Email!,
                PasswordHash = HashPassword("123456"),
                RoleId = role.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            await _repo.AddStudent(tk, model);

            return Ok("Thêm student thành công");
        }

        [HttpDelete("students/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await _repo.DeleteStudent(id);
            return Ok("Xóa student thành công");
        }

        // ===================== HASH PASSWORD =====================

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}