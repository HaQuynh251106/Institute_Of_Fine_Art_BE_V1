using Institute_Of_Fine_Art_BE.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Institute_Of_Fine_Art_BE.Controllers
{
    [Route("api/manager/council")] // Đổi route cho khớp với React
    [ApiController]
    [Authorize(Roles = "Administrator,Manager")]
    public class ContestBoardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContestBoardController(AppDbContext context)
        {
            _context = context;
        }

        // 0. [MỚI THÊM CỨU TRỢ 404] LẤY DANH SÁCH CUỘC THI CHO DROPDOWN
        [HttpGet("contests")]
        public async Task<IActionResult> GetContestsForDropdown()
        {
            // Lưu ý: Nếu DB của mày bảng tên là Contests và cột là Name, nhớ đổi lại nhé
            var contests = await _context.CuocThis
                .Select(c => new {
                    ContestId = c.ContestId,
                    ContestName = c.ContestName // Hoặc TenCuocThi
                })
                .ToListAsync();

            return Ok(contests);
        }

        // 1. LẤY DANH SÁCH GIÁM KHẢO ĐANG TRONG HỘI ĐỒNG
        [HttpGet("{contestId}")]
        public async Task<IActionResult> GetCouncilMembers(int contestId, [FromQuery] int roleId = 2)
        {
            // Vẫn dùng logic xịn của mày để join lấy tên nhân viên
            var members = await _context.HoiDongChamThis
                .Where(h => h.ContestId == contestId)
                .Join(_context.HoSoNhanViens,
                      h => h.StaffId,
                      nv => nv.StaffId,
                      (h, nv) => new {
                          StaffId = h.StaffId,
                          FullName = nv.FullName // React cần cái này để hiện tên
                      })
                .ToListAsync();

            return Ok(members);
        }

        // 2. LẤY DANH SÁCH STAFF CHƯA VÀO HỘI ĐỒNG (BẢN CHỐNG ĐỘT QUỴ CHO EF CORE)
        [HttpGet("{contestId}/available-staff")]
        public async Task<IActionResult> GetAvailableStaff(int contestId, [FromQuery] int roleId = 2)
        {
            try
            {
                // Viết cú pháp y hệt SQL, EF Core dịch phát ăn ngay không bao giờ báo lỗi
                var available = await (from nv in _context.HoSoNhanViens
                                       join t in _context.TaiKhoans on nv.UserId equals t.UserId
                                       where t.RoleId == roleId // Phải là Staff
                                       where !_context.HoiDongChamThis.Any(h => h.ContestId == contestId && h.StaffId == nv.StaffId) // KHÔNG ĐƯỢC nằm trong hội đồng này
                                       select new
                                       {
                                           StaffId = nv.StaffId,
                                           FullName = nv.FullName
                                       }).ToListAsync();

                return Ok(available);
            }
            catch (Exception ex)
            {
                Console.WriteLine("LỖI RỒI CỤ ƠI: " + ex.Message);
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // 3. THÊM 1 NGƯỜI VÀO HỘI ĐỒNG (Tương ứng nút Assign)
        [HttpPost]
        public async Task<IActionResult> AddStaffToCouncil([FromBody] CouncilRequest dto)
        {
            int targetRoleId = 2; // Ép cứng role Staff

            // BẪY PHÒNG THỦ CỦA MÀY: Kiểm tra xem StaffId có chuẩn Role không
            var isValidRole = await _context.HoSoNhanViens
                .AnyAsync(nv => nv.StaffId == dto.StaffId &&
                                _context.TaiKhoans.Any(t => t.UserId == nv.UserId && t.RoleId == targetRoleId));

            if (!isValidRole) return BadRequest("Nhân viên này không có quyền làm giám khảo.");

            // Tránh thêm trùng
            var exists = await _context.HoiDongChamThis
                .AnyAsync(h => h.ContestId == dto.ContestId && h.StaffId == dto.StaffId);

            if (exists) return BadRequest("Giám khảo này đã có trong hội đồng.");

            _context.HoiDongChamThis.Add(new HoiDongChamThi
            {
                ContestId = dto.ContestId,
                StaffId = dto.StaffId
            });

            await _context.SaveChangesAsync();
            return Ok(new { message = "Thêm giám khảo thành công!" });
        }

        // 4. GỠ 1 NGƯỜI KHỎI HỘI ĐỒNG (Tương ứng nút Remove)
        [HttpDelete("{contestId}/{staffId}")]
        public async Task<IActionResult> RemoveStaffFromCouncil(int contestId, int staffId)
        {
            var record = await _context.HoiDongChamThis
                .FirstOrDefaultAsync(h => h.ContestId == contestId && h.StaffId == staffId);

            if (record == null) return BadRequest("Không tìm thấy giám khảo trong hội đồng.");

            // Có thể thêm bẫy: Không cho xóa nếu ông này đã chấm điểm bài nào đó rồi (Tùy mày)

            _context.HoiDongChamThis.Remove(record);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã gỡ giám khảo khỏi hội đồng!" });
        }
    }

    // DTO để hứng dữ liệu từ React gửi lên
    public class CouncilRequest
    {
        public int ContestId { get; set; }
        public int StaffId { get; set; }
    }
}