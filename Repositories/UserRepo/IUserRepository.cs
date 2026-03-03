using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Repositories.UserRepo
{
    public interface IUserRepository
    {
        // AUTH
        Task<TaiKhoan?> GetByUsernameAsync(string username);

        // STAFF
        Task<List<HoSoNhanVien>> GetAllStaff();
        Task<HoSoNhanVien?> GetStaffById(int id);
        Task AddStaff(TaiKhoan tk, HoSoNhanVien nv);
        Task DeleteStaff(int id);

        // STUDENT
        Task<List<HoSoHocVien>> GetAllStudents();
        Task<HoSoHocVien?> GetStudentById(int id);
        Task AddStudent(TaiKhoan tk, HoSoHocVien hv);
        Task DeleteStudent(int id);

        Task<HoSoHocVien?> GetStudentByEmailAsync(string email);
        Task<HoSoNhanVien?> GetStaffByEmailAsync(string email);
    }
}