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
            // Lấy tài khoản kèm theo thông tin VaiTro (Role)
            return await _context.TaiKhoans
                .Include(t => t.Role)
                .FirstOrDefaultAsync(t => t.Username == username && t.IsActive == true);
        }
        

        public async Task<TaiKhoan?> CreateStudentAsync(CreateStudentDto dto)
            {
                // 1. Tìm RoleId của Student tự động dựa vào tên Role
                var studentRole = await _context.VaiTros.FirstOrDefaultAsync(r => r.RoleName == "Student");

                if (studentRole == null)
                    throw new Exception("Lỗi hệ thống: Không tìm thấy Role 'Student' trong database.");

                // 2. Khởi tạo đối tượng TaiKhoan
                var newAccount = new TaiKhoan
                {
                    Username = dto.Username,
                    PasswordHash = dto.Password, // Ghi chú bảo vệ đồ án: Chỗ này thực tế cần dùng thư viện BCrypt để hash.
                    RoleId = studentRole.RoleId,
                    IsActive = true,
                    CreatedAt = DateTime.Now,

                    // 3. Khởi tạo luôn HoSoHocVien lồng bên trong (Navigation Property)
                    HoSoHocVien = new HoSoHocVien
                    {
                        FullName = dto.FullName,
                        Email = dto.Email,
                        Phone = dto.Phone,
                        EnrollmentDate = DateOnly.FromDateTime(DateTime.Now),
                        Status = "Active"
                    }
                };

                // 4. EF Core sẽ tự động Insert vào bảng TaiKhoan, lấy ID vừa tạo rồi Insert tiếp vào bảng HoSoHocVien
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
            var staffRole = await _context.VaiTros.FirstOrDefaultAsync(r => r.RoleName == "Staff");
            if (staffRole == null) throw new Exception("Không tìm thấy Role 'Staff'.");

            var newAccount = new TaiKhoan
            {
                Username = dto.Username,
                PasswordHash = dto.Password,
                RoleId = staffRole.RoleId,
                IsActive = true,
                CreatedAt = DateTime.Now,
                HoSoNhanVien = new HoSoNhanVien
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Phone = dto.Phone,
                    Position = dto.Position,
                    HandledClass = dto.HandledClass,
                    HandledSubject = dto.HandledSubject,
                    JoinDate = DateOnly.FromDateTime(DateTime.Now)
                }
            };

            _context.TaiKhoans.Add(newAccount);
            await _context.SaveChangesAsync();
            return newAccount;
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
                    HandledClass = h.HandledClass,
                    HandledSubject = h.HandledSubject,
                    IsActive = h.User != null ? h.User.IsActive : false
                })
                .ToListAsync();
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
        public async Task<bool> ChangePasswordAsync(int userId, string newPassword)
        {
            var account = await _context.TaiKhoans.FindAsync(userId);
            if (account == null) return false;

            // Gán mật khẩu mới (Nếu có yêu cầu bảo mật cao, hãy băm chuỗi này bằng BCrypt trước khi gán)
            account.PasswordHash = newPassword;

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