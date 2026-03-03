using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Services.AuthService
{
    public interface IUserService
    {
        Task<List<HoSoNhanVien>> GetAllStaff();
        Task<List<HoSoHocVien>> GetAllStudents();

        Task CreateStaff(CreateStaffDTO dto);
        Task CreateStudent(CreateStudentDTO dto);

        Task DeleteStaff(int id);
        Task DeleteStudent(int id);
    }
}