using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;

namespace Institute_Of_Fine_Art_BE.Services.AuthService
{
    public interface IAuthService
    {
        Task<string?> Login(LoginDTO dto);
        Task<object?> GetProfileAsync(string username);
    }
}