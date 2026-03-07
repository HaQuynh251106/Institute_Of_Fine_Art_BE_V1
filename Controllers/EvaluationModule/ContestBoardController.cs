using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.Models;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Controllers
{
    [Route("api/admin/contest-board")]
    [ApiController]
    [Authorize(Roles = "Manager")]
    public class ContestBoardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContestBoardController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Lấy danh sách thành viên hiện tại của hội đồng theo ContestId
        [HttpGet("{contestId}")]
        public async Task<IActionResult> GetBoardByContest(int contestId, [FromQuery] int roleId = 2)
        {
            // Mày cần Join sang bảng TaiKhoan để check RoleId
            var board = await _context.HoiDongChamThis
                .Where(h => h.ContestId == contestId)
                // Giả sử h.StaffId liên kết với UserId trong bảng TaiKhoan
                .Where(h => _context.TaiKhoans.Any(t => t.UserId == h.StaffId && t.RoleId == roleId))
                .Select(h => new { h.StaffId })
                .ToListAsync();

            return Ok(board);
        }

        [HttpPost]
        public async Task<IActionResult> AssignBoard([FromBody] AssignBoardDTO dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Xóa những ông cũ có cùng Role đó trong cuộc thi này
                var oldBoard = _context.HoiDongChamThis
                    .Where(h => h.ContestId == dto.ContestId)
                    .Where(h => _context.TaiKhoans.Any(t => t.UserId == h.StaffId && t.RoleId == dto.RoleId));

                _context.HoiDongChamThis.RemoveRange(oldBoard);

                // 2. Thêm danh sách mới
                foreach (var sId in dto.StaffIds)
                {
                    // Kiểm tra xem ông này có đúng RoleId yêu cầu không
                    var isValidRole = await _context.TaiKhoans
                        .AnyAsync(t => t.UserId == sId && t.RoleId == dto.RoleId);

                    if (isValidRole)
                    {
                        _context.HoiDongChamThis.Add(new HoiDongChamThi
                        {
                            ContestId = dto.ContestId,
                            StaffId = sId
                        });
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Ok(new { message = $"Đã cập nhật hội đồng cho Role {dto.RoleId} thành công!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, ex.Message);
            }
        }
    }
}