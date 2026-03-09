using Institute_Of_Fine_Art_BE.DTOs.UserDTOs;
using Institute_Of_Fine_Art_BE.Models; // Dùng chung models từ DB First
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Repositories.UserRepo
{

    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TaiKhoan?> GetAccountByUsernameAsync(string username)
        {
            return await _context.TaiKhoans
                .Include(t => t.Role)
                .FirstOrDefaultAsync(t => t.Username == username && t.IsActive == true);
        }


        public async Task<TaiKhoan?> CreateStudentAsync(CreateStudentDto dto)
        {
            var studentRole = await _context.VaiTros.FirstOrDefaultAsync(r => r.RoleName == "Student");
            if (studentRole == null) throw new Exception("Không tìm thấy Role Student.");

            var newAccount = new TaiKhoan
            {
                Username = dto.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // Băm mật khẩu
                RoleId = studentRole.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now,
                HoSoHocVien = new HoSoHocVien
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    EnrollmentDate = DateOnly.FromDateTime(DateTime.Now),
                    Status = "Active"
                }
            };

            _context.TaiKhoans.Add(newAccount);
            await _context.SaveChangesAsync();
            return newAccount;
        }
        // 1. Lấy danh sách Học viên
        public async Task<List<StudentResponseDto>> GetAllStudentsAsync()
        {
            return await _context.HoSoHocViens
                .Include(h => h.User) // Join với bảng TaiKhoan
                .Select(h => new StudentResponseDto
                {
                    // Thêm fallback an toàn: Nếu UserId null thì cho bằng 0
                    UserId = h.UserId ?? 0,
                    StudentId = h.StudentId,
                    // Nếu User bị null thì để chuỗi mặc định, tránh crash
                    Username = h.User != null ? h.User.Username : "Chưa có tài khoản",
                    FullName = h.FullName,
                    Email = h.Email,
                    Phone = h.Phone,
                    Status = h.Status,
                    EnrollmentDate = h.EnrollmentDate,
                    IsActive = h.User != null ? h.User.IsActive : false
                })
                .ToListAsync();
        }

        // 2. Cập nhật thông tin Học viên
        public async Task<bool> UpdateStudentAsync(int studentId, UpdateStudentDto dto)
        {
            var student = await _context.HoSoHocViens.FindAsync(studentId);
            if (student == null) return false;

            student.FullName = dto.FullName;
            student.Email = dto.Email;
            student.Phone = dto.Phone;
            student.Status = dto.Status;

            _context.HoSoHocViens.Update(student);
            await _context.SaveChangesAsync();
            return true;
        }

        // 3. Xóa mềm (Vô hiệu hóa tài khoản)
        public async Task<bool> DeactivateStudentAsync(int studentId)
        {
            var student = await _context.HoSoHocViens
                .Include(h => h.User)
                .FirstOrDefaultAsync(h => h.StudentId == studentId);

            if (student == null || student.User == null) return false;

            // Chuyển trạng thái IsActive thành false thay vì xóa hẳn
            student.User.IsActive = false;

            _context.TaiKhoans.Update(student.User);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<TaiKhoan?> CreateStaffAsync(CreateStaffDto dto)
        {
            // 1. DÙNG TRANSACTION ĐỂ ĐẢM BẢO "ĐƯỢC ĂN CẢ, NGÃ VỀ KHÔNG"
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 2. CHECK TRÙNG USERNAME TRƯỚC KHI LÀM (Tránh lỗi 500 do trùng lặp)
                var exists = await _context.TaiKhoans.AnyAsync(u => u.Username == dto.Username);
                if (exists) throw new Exception($"Tên tài khoản '{dto.Username}' đã tồn tại rồi!");

                var staffRole = await _context.VaiTros.FirstOrDefaultAsync(r => r.RoleName == "Staff");
                if (staffRole == null) throw new Exception("Không tìm thấy Role Staff trong DB.");

                // 3. TẠO TÀI KHOẢN TRƯỚC
                var newAccount = new TaiKhoan
                {
                    Username = dto.Username,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), // Băm chuẩn BCrypt
                    RoleId = staffRole.RoleId,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _context.TaiKhoans.Add(newAccount);
                await _context.SaveChangesAsync(); // Lưu để lấy UserId mới sinh ra

                // 4. TẠO HỒ SƠ NHÂN VIÊN (Dùng UserId vừa lấy được)
                var newProfile = new HoSoNhanVien
                {
                    UserId = newAccount.UserId, // Gán ID trực tiếp cho chắc cú
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Position = string.IsNullOrEmpty(dto.Position) ? "Staff" : dto.Position, // Tránh lỗi NOT NULL
                                                                                            // Dùng DateTime thay vì DateOnly để tránh lỗi mapping SQL
                    JoinDate = DateOnly.FromDateTime(DateTime.Now)
                };

                _context.HoSoNhanViens.Add(newProfile);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync(); // Xác nhận lưu cả 2 bảng
                return newAccount;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                // 🛑 MÓC TẬN RUỘT LỖI GỬI VỀ CHO REACT XEM
                var innerMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception("Lỗi hệ thống: " + innerMsg);
            }
        }

        // 2. Lấy danh sách Staff
        public async Task<List<StaffResponseDto>> GetAllStaffsAsync()
        {
            return await _context.HoSoNhanViens
                .Include(h => h.User)
                .Select(h => new StaffResponseDto
                {
                    UserId = h.UserId ?? 0,
                    StaffId = h.StaffId,
                    Username = h.User != null ? h.User.Username : "Chưa có tài khoản",
                    FullName = h.FullName,
                    Email = h.Email,
                    Phone = h.Phone,
                    Position = h.Position,
                    JoinDate = h.JoinDate,
                    RoleId = h.User != null ? (h.User.RoleId ?? 0) : 0,
                    IsActive = h.User != null ? h.User.IsActive : false
                }).ToListAsync();
        }

        // 3. Cập nhật Staff
        public async Task<bool> UpdateStaffAsync(int staffId, UpdateStaffDto dto)
        {
            var staff = await _context.HoSoNhanViens.FindAsync(staffId);
            if (staff == null) return false;

            staff.FullName = dto.FullName;
            staff.Email = dto.Email;
            staff.Phone = dto.Phone;
            staff.Position = dto.Position;
            staff.HandledClass = dto.HandledClass;
            staff.HandledSubject = dto.HandledSubject;

            _context.HoSoNhanViens.Update(staff);
            await _context.SaveChangesAsync();
            return true;
        }

        // 4. Xóa mềm Staff
        public async Task<bool> DeactivateStaffAsync(int staffId)
        {
            var staff = await _context.HoSoNhanViens
                .Include(h => h.User)
                .FirstOrDefaultAsync(h => h.StaffId == staffId);

            if (staff == null || staff.User == null) return false;

            staff.User.IsActive = false;
            _context.TaiKhoans.Update(staff.User);
            await _context.SaveChangesAsync();
            return true;
        }
        // Lấy chi tiết 1 Sinh viên
        public async Task<StudentResponseDto?> GetStudentByIdAsync(int studentId)
        {
            return await _context.HoSoHocViens
                .Include(h => h.User)
                .Where(h => h.StudentId == studentId)
                .Select(h => new StudentResponseDto
                {
                    // Thêm fallback an toàn: Nếu UserId null thì cho bằng 0
                    UserId = h.UserId ?? 0,
                    StudentId = h.StudentId,
                    // Nếu User bị null thì để chuỗi mặc định, tránh crash
                    Username = h.User != null ? h.User.Username : "Chưa có tài khoản",
                    FullName = h.FullName,
                    Email = h.Email,
                    Phone = h.Phone,
                    Status = h.Status,
                    EnrollmentDate = h.EnrollmentDate,
                    IsActive = h.User != null ? h.User.IsActive : false
                })
                .FirstOrDefaultAsync();
        }

        // Lấy chi tiết 1 Nhân viên (Staff)
        public async Task<StaffResponseDto?> GetStaffByIdAsync(int staffId)
        {
            return await _context.HoSoNhanViens
                .Include(h => h.User)
                .Where(h => h.StaffId == staffId)
                .Select(h => new StaffResponseDto
                {
                    UserId = h.UserId ?? 0,
                    StaffId = h.StaffId,
                    Username = h.User != null ? h.User.Username : "Chưa có tài khoản",
                    FullName = h.FullName,
                    Email = h.Email,
                    Phone = h.Phone,
                    Position = h.Position,
                    JoinDate = h.JoinDate,
                    HandledClass = h.HandledClass,
                    HandledSubject = h.HandledSubject,
                    IsActive = h.User != null ? h.User.IsActive : false
                })
                .FirstOrDefaultAsync();
        }
        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var account = await _context.TaiKhoans.FindAsync(userId);
            if (account == null) return false;

            // Verify bằng BCrypt mật khẩu cũ
            if (!BCrypt.Net.BCrypt.Verify(oldPassword, account.PasswordHash)) return false;

            account.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _context.TaiKhoans.Update(account);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<int?> GetStudentIdByUserIdAsync(int userId)
        {
            var student = await _context.HoSoHocViens.FirstOrDefaultAsync(s => s.UserId == userId);
            return student?.StudentId; // Trả về StudentId nếu tìm thấy, không thì trả về null
        }

        public async Task<int?> GetStaffIdByUserIdAsync(int userId)
        {
            var staff = await _context.HoSoNhanViens.FirstOrDefaultAsync(s => s.UserId == userId);
            return staff?.StaffId; // Trả về StaffId nếu tìm thấy, không thì trả về null
        }
    }
}