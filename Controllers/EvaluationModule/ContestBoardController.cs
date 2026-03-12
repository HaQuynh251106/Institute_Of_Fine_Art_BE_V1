using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Controllers
{
    [Route("api/admin/contest-board")]
    [ApiController]
    // Mở rộng quyền: Cho phép cả Admin và Manager được phép phân công
    [Authorize(Roles = "Administrator,Manager")]
    public class ContestBoardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContestBoardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("{contestId}")]
        public async Task<IActionResult> GetBoardByContest(int contestId, [FromQuery] int roleId = 2)
        {
            // 🛑 SỬA: Join qua bảng HoSoNhanVien để lấy đúng UserId từ StaffId
            var board = await _context.HoiDongChamThis
                .Where(h => h.ContestId == contestId)
                .Where(h => _context.HoSoNhanViens.Any(nv =>
                    nv.StaffId == h.StaffId &&
                    _context.TaiKhoans.Any(t => t.UserId == nv.UserId && t.RoleId == roleId)))
                .Select(h => new { h.StaffId })
                .ToListAsync();

            return Ok(board);
        }

        [HttpPost]
        public async Task<IActionResult> AssignBoard([FromBody] AssignBoardDTO dto)
        {
            int targetRoleId = dto.RoleId > 0 ? dto.RoleId : 2;
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. 🛑 SỬA: Xóa cũ dựa trên liên kết StaffId -> HoSoNhanVien -> TaiKhoan
                var oldBoard = _context.HoiDongChamThis
                    .Where(h => h.ContestId == dto.ContestId)
                    .Where(h => _context.HoSoNhanViens.Any(nv =>
                        nv.StaffId == h.StaffId &&
                        _context.TaiKhoans.Any(t => t.UserId == nv.UserId && t.RoleId == targetRoleId)));

                _context.HoiDongChamThis.RemoveRange(oldBoard);

                // 2. Thêm danh sách mới
                foreach (var sId in dto.StaffIds)
                {
                    // 🛑 SỬA: Kiểm tra xem sId (StaffId) này có thuộc TaiKhoan có Role chuẩn không
                    var isValidRole = await _context.HoSoNhanViens
                        .AnyAsync(nv => nv.StaffId == sId &&
                                       _context.TaiKhoans.Any(t => t.UserId == nv.UserId && t.RoleId == targetRoleId));

                    if (isValidRole)
                    {
                        _context.HoiDongChamThis.Add(new HoiDongChamThi
                        {
                            ContestId = dto.ContestId,
                            StaffId = sId // Lưu StaffId (số 6) chứ không phải UserId (số 12)
                        });
                    }
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
                return Ok(new { message = "The council has been successfully updated!" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { message = "Server error: " + ex.Message });
            }
        }
    }
}