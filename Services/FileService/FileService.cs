using Microsoft.AspNetCore.Http;

namespace Institute_Of_Fine_Art_BE.Services.FileService
{
    public class FileService : IFileService
    {
        public async Task<string> SaveImageAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0) return null;

            // 1. Tạo đường dẫn tới thư mục Uploads (Nằm ngay trong thư mục gốc của project)
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", folderName);

            // Nếu thư mục chưa tồn tại thì tự động tạo mới
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // 2. Đổi tên file để không bao giờ bị trùng (Dùng Guid mã hóa)
            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // 3. Thực hiện File I/O: Copy file từ RAM xuống ổ cứng
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            // 4. Trả về đường dẫn tương đối để lưu vào Database
            return $"/Uploads/{folderName}/{uniqueFileName}";
        }

        public void DeleteImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;

            // Biến đổi đường dẫn web (/Uploads/...) thành đường dẫn vật lý trên ổ C:
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), imagePath.TrimStart('/'));

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}