using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Institute_Of_Fine_Art_BE.Services.FileService;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.CompetitionModule
{
    [Route("api/student/submissions")]
    [ApiController]
    public class StudentSubmissionController : ControllerBase
    {
        private readonly ISubmissionRepository _submissionRepo;
        private readonly IFileService _fileService;

        // Tiêm cả Repository và FileService vào Controller
        public StudentSubmissionController(ISubmissionRepository submissionRepo, IFileService fileService)
        {
            _submissionRepo = submissionRepo;
            _fileService = fileService;
        }

        [HttpPost]
        public async Task<IActionResult> SubmitArtwork([FromForm] SubmissionCreateDTO dto)
        {
            // 1. Dùng FileService để lưu ảnh vào thư mục Uploads/Competitions
            var imagePath = await _fileService.SaveImageAsync(dto.ImageFile, "Competitions");

            if (imagePath == null) return BadRequest("Vui lòng tải lên file ảnh tác phẩm hợp lệ.");

            // 2. Chuyển DTO thành Model chuẩn bị lưu Database
            var newSubmission = new BaiNop
            {
                ContestId = dto.ContestId,
                StudentId = dto.StudentId,
                ImagePath = imagePath, // Lưu đường dẫn vừa được sinh ra
                Description = dto.Description,
                Quotation = dto.Quotation,
                Story = dto.Story,
                Poem = dto.Poem,
                SubmitDate = DateTime.Now,
                IsLate = false
            };

            // 3. Gọi Repository để lưu xuống SQL Server
            var result = await _submissionRepo.SubmitArtworkAsync(newSubmission);

            return Ok(new { message = "Nộp bài dự thi thành công!", submissionId = result.SubmissionId });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArtwork(int id, [FromForm] SubmissionUpdateDTO dto)
        {
            // 1. Tìm bài nộp trong Database
            var existingSubmission = await _submissionRepo.GetSubmissionByIdAsync(id);
            if (existingSubmission == null)
                return NotFound("Không tìm thấy bài dự thi này.");

            // 2. CHECK DEADLINE (LOGIC QUAN TRỌNG NHẤT)
            if (DateTime.Now > existingSubmission.Contest.EndDate)
            {
                return BadRequest("Cuộc thi đã kết thúc. Bạn không thể chỉnh sửa bài nộp nữa.");
            }

            // 3. Xử lý File ảnh (Nếu sinh viên có upload ảnh mới)
            if (dto.ImageFile != null)
            {
                // 3.1. Lưu ảnh mới
                var newImagePath = await _fileService.SaveImageAsync(dto.ImageFile, "Competitions");

                // 3.2. Xóa ảnh cũ đi cho sạch ổ cứng
                _fileService.DeleteImage(existingSubmission.ImagePath);

                // 3.3. Cập nhật đường dẫn mới
                existingSubmission.ImagePath = newImagePath;
            }

            // 4. Cập nhật các trường văn bản
            existingSubmission.Description = dto.Description;
            existingSubmission.Quotation = dto.Quotation;
            existingSubmission.Story = dto.Story;
            existingSubmission.Poem = dto.Poem;

            // 5. Lưu xuống DB
            await _submissionRepo.UpdateSubmissionAsync(existingSubmission);

            return Ok(new { message = "Cập nhật bài dự thi thành công!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArtwork(int id)
        {
            // 1. Tìm bài nộp cần xóa trong DB
            var existingSubmission = await _submissionRepo.GetSubmissionByIdAsync(id);
            if (existingSubmission == null)
                return NotFound("Không tìm thấy bài dự thi này.");

            // 2. CHECK DEADLINE (Giống hệt lúc Update)
            // Lưu ý: Dùng chữ .Contest giống như bạn đã sửa lỗi hôm trước nhé
            if (DateTime.Now > existingSubmission.Contest.EndDate)
            {
                return BadRequest("Cuộc thi đã kết thúc hoặc đang chấm điểm. Bạn không thể rút bài nộp.");
            }

            // 3. Xóa file ảnh vật lý cho sạch server
            _fileService.DeleteImage(existingSubmission.ImagePath);

            // 4. Xóa dữ liệu trong SQL Server
            await _submissionRepo.DeleteSubmissionAsync(existingSubmission);

            return Ok(new { message = "Đã rút bài dự thi thành công!" });
        }

        // Tạm thời truyền studentId qua URL để dễ test trên Swagger. 
        // Sau này khi Thành viên 1 làm xong tính năng Đăng nhập (JWT), ta sẽ lấy studentId tự động từ Token.
        [HttpGet("history/{studentId}")]
        public async Task<IActionResult> GetSubmissionHistory(int studentId)
        {
            var history = await _submissionRepo.GetStudentSubmissionHistoryAsync(studentId);

            if (history == null || !history.Any())
            {
                return Ok(new { message = "Bạn chưa nộp bài dự thi nào." });
            }

            return Ok(history);
        }
    }
}