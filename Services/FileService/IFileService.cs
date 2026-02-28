using Microsoft.AspNetCore.Http;

namespace Institute_Of_Fine_Art_BE.Services.FileService
{
    public interface IFileService
    {
        // Hàm nhận file và tên thư mục con, trả về đường dẫn file sau khi lưu
        Task<string> SaveImageAsync(IFormFile file, string folderName);
        void DeleteImage(string imagePath);
    }
}