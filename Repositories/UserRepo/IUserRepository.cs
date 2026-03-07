using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Models; // Dùng chung models từ DB First
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Repositories.UserRepo
{
    public interface IUserRepository
    {
        Task<TaiKhoan?> GetAccountByUsernameAsync(string username);
        Task<TaiKhoan?> CreateStudentAsync(CreateStudentDto dto);
        Task<List<StudentResponseDto>> GetAllStudentsAsync();
        Task<bool> UpdateStudentAsync(int studentId, UpdateStudentDto dto);
        Task<bool> DeactivateStudentAsync(int studentId);
        Task<TaiKhoan?> CreateStaffAsync(CreateStaffDto dto);
        Task<List<StaffResponseDto>> GetAllStaffsAsync();
        Task<bool> UpdateStaffAsync(int staffId, UpdateStaffDto dto);
        Task<bool> DeactivateStaffAsync(int staffId);
        Task<StudentResponseDto?> GetStudentByIdAsync(int studentId);
        Task<StaffResponseDto?> GetStaffByIdAsync(int staffId);
        Task<bool> ChangePasswordAsync(int userId, string newPassword);
        Task<int?> GetStudentIdByUserIdAsync(int userId);
        Task<int?> GetStaffIdByUserIdAsync(int userId);
    }
}