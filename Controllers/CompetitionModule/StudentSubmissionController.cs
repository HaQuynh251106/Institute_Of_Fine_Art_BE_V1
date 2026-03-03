using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo; // Thêm thư viện này để gọi UserRepo
using Institute_Of_Fine_Art_BE.Services.FileService;

namespace Institute_Of_Fine_Art_BE.Controllers.CompetitionModule
{
    [Route("api/student/submissions")]
    [ApiController]
    [Authorize(Roles = "Student")] // Yêu cầu phải đăng nhập với quyền Student
    public class StudentSubmissionController : ControllerBase
    {
        private readonly ISubmissionRepository _submissionRepo;
        private readonly IFileService _fileService;
        private readonly IUserRepository _userRepo; // Tiêm thêm UserRepository của Thành viên 1

        public StudentSubmissionController(
            ISubmissionRepository submissionRepo,
            IFileService fileService,
            IUserRepository userRepo)
        {
            _submissionRepo = submissionRepo;
            _fileService = fileService;
            _userRepo = userRepo;
        }

        // HÀM HỖ TRỢ: Lấy ID của học viên đang đăng nhập từ JWT Token
        private async Task<int?> GetCurrentStudentIdAsync()
        {
            var email = User.FindFirst(ClaimTypes.Name)?.Value;
            if (string.IsNullOrEmpty(email)) return null;

            var student = await _userRepo.GetStudentByEmailAsync(email);
            return student?.StudentId; 
        }

        [HttpPost]
        public async Task<IActionResult> SubmitArtwork([FromForm] SubmissionCreateDTO dto)
        {
            // 1. Tự động lấy StudentId từ người đang đăng nhập
            var studentId = await GetCurrentStudentIdAsync();
            if (studentId == null)
                return Unauthorized("Không xác định được danh tính học viên.");

            // 2. Dùng FileService để lưu ảnh vào thư mục Uploads/Competitions
            var imagePath = await _fileService.SaveImageAsync(dto.ImageFile, "Competitions");

            if (imagePath == null) return BadRequest("Vui lòng tải lên file ảnh tác phẩm hợp lệ.");

            // 3. Chuyển DTO thành Model chuẩn bị lưu Database
            var newSubmission = new BaiNop
            {
                ContestId = dto.ContestId,
                StudentId = studentId.Value, // Lấy ID an toàn từ server, không dùng dto.StudentId nữa
                ImagePath = imagePath,
                Description = dto.Description,
                Quotation = dto.Quotation,
                Story = dto.Story,
                Poem = dto.Poem,
                SubmitDate = DateTime.Now,
                IsLate = false
            };

            // 4. Gọi Repository để lưu xuống SQL Server
            var result = await _submissionRepo.SubmitArtworkAsync(newSubmission);

            return Ok(new { message = "Nộp bài dự thi thành công!", submissionId = result.SubmissionId });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArtwork(int id, [FromForm] SubmissionUpdateDTO dto)
        {
            var studentId = await GetCurrentStudentIdAsync();

            // 1. Tìm bài nộp trong Database
            var existingSubmission = await _submissionRepo.GetSubmissionByIdAsync(id);
            if (existingSubmission == null)
                return NotFound("Không tìm thấy bài dự thi này.");

            // BẢO MẬT: Kiểm tra xem bài nộp này có đúng là của sinh viên đang đăng nhập không
            if (existingSubmission.StudentId != studentId)
                return Forbid("Bạn không có quyền chỉnh sửa bài nộp của người khác.");

            // 2. CHECK DEADLINE (LOGIC QUAN TRỌNG NHẤT)
            if (DateTime.Now > existingSubmission.Contest.EndDate)
            {
                return BadRequest("Cuộc thi đã kết thúc. Bạn không thể chỉnh sửa bài nộp nữa.");
            }

            // 3. Xử lý File ảnh (Nếu sinh viên có upload ảnh mới)
            if (dto.ImageFile != null)
            {
                var newImagePath = await _fileService.SaveImageAsync(dto.ImageFile, "Competitions");
                _fileService.DeleteImage(existingSubmission.ImagePath);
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
            var studentId = await GetCurrentStudentIdAsync();

            // 1. Tìm bài nộp cần xóa trong DB
            var existingSubmission = await _submissionRepo.GetSubmissionByIdAsync(id);
            if (existingSubmission == null)
                return NotFound("Không tìm thấy bài dự thi này.");

            // BẢO MẬT: Kiểm tra quyền sở hữu
            if (existingSubmission.StudentId != studentId)
                return Forbid("Bạn không có quyền xóa bài nộp của người khác.");

            // 2. CHECK DEADLINE 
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

        // Đã xóa {studentId} khỏi URL vì giờ ta lấy từ Token
        [HttpGet("history")]
        public async Task<IActionResult> GetSubmissionHistory()
        {
            // Tự động lấy StudentId từ Token của Thành viên 1
            var studentId = await GetCurrentStudentIdAsync();
            if (studentId == null)
                return Unauthorized("Không xác định được danh tính học viên.");

            var history = await _submissionRepo.GetStudentSubmissionHistoryAsync(studentId.Value);

            if (history == null || !history.Any())
            {
                return Ok(new { message = "Bạn chưa nộp bài dự thi nào." });
            }

            return Ok(history);
        }
    }
}