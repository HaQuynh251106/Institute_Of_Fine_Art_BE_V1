using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo;
using Institute_Of_Fine_Art_BE.Repositories.UserRepo;
using Institute_Of_Fine_Art_BE.Services.FileService;

namespace Institute_Of_Fine_Art_BE.Controllers.CompetitionModule
{
    [Route("api/student/submissions")]
    [ApiController]
    [Authorize(Roles = "Student")]

    public class StudentSubmissionController : ControllerBase
    {
        private readonly ISubmissionRepository _submissionRepo;
        private readonly IFileService _fileService;
        private readonly IUserRepository _userRepo;

        public StudentSubmissionController(
            ISubmissionRepository submissionRepo,
            IFileService fileService,
            IUserRepository userRepo)
        {
            _submissionRepo = submissionRepo;
            _fileService = fileService;
            _userRepo = userRepo;
        }

        // ĐÃ SỬA: Lấy UserId từ Token bằng NameIdentifier, sau đó gọi Repo tìm StudentId
        private async Task<int?> GetCurrentStudentIdAsync()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return null;
            }

            return await _userRepo.GetStudentIdByUserIdAsync(userId);
        }

        [HttpPost]
        public async Task<IActionResult> SubmitArtwork([FromForm] SubmissionCreateDTO dto)
        {
            var studentId = await GetCurrentStudentIdAsync();
            if (studentId == null)
                return Unauthorized("Không xác định được danh tính học viên.");

            var imagePath = await _fileService.SaveImageAsync(dto.ImageFile, "Competitions");

            if (imagePath == null) return BadRequest("Vui lòng tải lên file ảnh tác phẩm hợp lệ.");

            var newSubmission = new BaiNop
            {
                ContestId = dto.ContestId,
                StudentId = studentId.Value,
                ImagePath = imagePath,
                Description = dto.Description,
                Quotation = dto.Quotation,
                Story = dto.Story,
                Poem = dto.Poem,
                SubmitDate = DateTime.Now,
                IsLate = false
            };

            var result = await _submissionRepo.SubmitArtworkAsync(newSubmission);

            return Ok(new { message = "Nộp bài dự thi thành công!", submissionId = result.SubmissionId });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArtwork(int id, [FromForm] SubmissionUpdateDTO dto)
        {
            var studentId = await GetCurrentStudentIdAsync();

            var existingSubmission = await _submissionRepo.GetSubmissionByIdAsync(id);
            if (existingSubmission == null)
                return NotFound("Không tìm thấy bài dự thi này.");

            if (existingSubmission.StudentId != studentId)
                return Forbid("Bạn không có quyền chỉnh sửa bài nộp của người khác.");

            if (DateTime.Now > existingSubmission.Contest.EndDate)
            {
                return BadRequest("Cuộc thi đã kết thúc. Bạn không thể chỉnh sửa bài nộp nữa.");
            }

            if (dto.ImageFile != null)
            {
                var newImagePath = await _fileService.SaveImageAsync(dto.ImageFile, "Competitions");
                _fileService.DeleteImage(existingSubmission.ImagePath);
                existingSubmission.ImagePath = newImagePath;
            }

            existingSubmission.Description = dto.Description;
            existingSubmission.Quotation = dto.Quotation;
            existingSubmission.Story = dto.Story;
            existingSubmission.Poem = dto.Poem;

            await _submissionRepo.UpdateSubmissionAsync(existingSubmission);

            return Ok(new { message = "Cập nhật bài dự thi thành công!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArtwork(int id)
        {
            var studentId = await GetCurrentStudentIdAsync();

            var existingSubmission = await _submissionRepo.GetSubmissionByIdAsync(id);
            if (existingSubmission == null)
                return NotFound("Không tìm thấy bài dự thi này.");

            if (existingSubmission.StudentId != studentId)
                return Forbid("Bạn không có quyền xóa bài nộp của người khác.");

            if (DateTime.Now > existingSubmission.Contest.EndDate)
            {
                return BadRequest("Cuộc thi đã kết thúc hoặc đang chấm điểm. Bạn không thể rút bài nộp.");
            }

            _fileService.DeleteImage(existingSubmission.ImagePath);

            await _submissionRepo.DeleteSubmissionAsync(existingSubmission);

            return Ok(new { message = "Đã rút bài dự thi thành công!" });
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetSubmissionHistory()
        {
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