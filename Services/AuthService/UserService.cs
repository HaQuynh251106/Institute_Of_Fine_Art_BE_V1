using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;

namespace Institute_Of_Fine_Art_BE.Services.AuthService
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<HoSoNhanVien>> GetAllStaff()
            => await _repo.GetAllStaff();

        public async Task<List<HoSoHocVien>> GetAllStudents()
            => await _repo.GetAllStudents();

        public async Task CreateStaff(CreateStaffDTO dto)
        {
            var tk = new TaiKhoan
            {
                Username = dto.Username,
                PasswordHash = dto.Password,
                RoleId = dto.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var nv = new HoSoNhanVien
            {
                FullName = dto.HoTen,
                Email = dto.Email
            };

            await _repo.AddStaff(tk, nv);
        }

        public async Task CreateStudent(CreateStudentDTO dto)
        {
            var tk = new TaiKhoan
            {
                Username = dto.Username,
                PasswordHash = dto.Password,
                RoleId = 3, // giả sử 3 = Student
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            var hv = new HoSoHocVien
            {
                FullName = dto.HoTen,
                Email = dto.Email
            };

            await _repo.AddStudent(tk, hv);
        }

        public async Task DeleteStaff(int id)
            => await _repo.DeleteStaff(id);

        public async Task DeleteStudent(int id)
            => await _repo.DeleteStudent(id);
    }
}