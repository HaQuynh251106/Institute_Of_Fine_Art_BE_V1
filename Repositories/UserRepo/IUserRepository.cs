using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;

namespace Institute_Of_Fine_Art_BE.Repositories.UserRepo
{
    public interface IUserRepository
    {
        Task<TaiKhoan?> GetAccountByUsernameAsync(string username);
        Task<TaiKhoan?> CreateStudentAsync(CreateStudentDto dto);
        Task<TaiKhoan?> CreateStaffAsync(CreateStaffDto dto);
        Task<List<StudentResponseDto>> GetAllStudentsAsync();
        Task<List<StaffResponseDto>> GetAllStaffsAsync();
        Task<bool> UpdateStudentAsync(int studentId, UpdateStudentDto dto);
        Task<bool> UpdateStaffAsync(int staffId, UpdateStaffDto dto);
        Task<bool> DeactivateStudentAsync(int studentId);
        Task<bool> DeactivateStaffAsync(int staffId);
        Task<StudentResponseDto?> GetStudentByIdAsync(int studentId);
        Task<StaffResponseDto?> GetStaffByIdAsync(int staffId);
        // Sửa lại thành 3 tham số để Verify mật khẩu cũ
        Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
        Task<int?> GetStudentIdByUserIdAsync(int userId);
        Task<int?> GetStaffIdByUserIdAsync(int userId);
    }
}