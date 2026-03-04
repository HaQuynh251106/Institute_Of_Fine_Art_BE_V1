using Institute_Of_Fine_Art_BE.Models;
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

        // ===== STAFF =====

        public async Task<List<HoSoNhanVien>> GetAllStaff()
            => await _context.HoSoNhanViens.ToListAsync();

        public async Task<HoSoNhanVien?> GetStaffById(int id)
            => await _context.HoSoNhanViens.FindAsync(id);

        public async Task AddStaff(TaiKhoan tk, HoSoNhanVien nv)
        {
            _context.TaiKhoans.Add(tk);
            await _context.SaveChangesAsync();

            nv.UserId = tk.UserId;
            _context.HoSoNhanViens.Add(nv);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStaff(int id)
        {
            var nv = await _context.HoSoNhanViens.FindAsync(id);
            if (nv != null)
            {
                _context.HoSoNhanViens.Remove(nv);
                await _context.SaveChangesAsync();
            }
        }

        // ===== STUDENT =====

        public async Task<List<HoSoHocVien>> GetAllStudents()
            => await _context.HoSoHocViens.ToListAsync();

        public async Task<HoSoHocVien?> GetStudentById(int id)
            => await _context.HoSoHocViens.FindAsync(id);

        public async Task AddStudent(TaiKhoan tk, HoSoHocVien hv)
        {
            _context.TaiKhoans.Add(tk);
            await _context.SaveChangesAsync();

            hv.UserId = tk.UserId;
            _context.HoSoHocViens.Add(hv);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteStudent(int id)
        {
            var hv = await _context.HoSoHocViens.FindAsync(id);
            if (hv != null)
            {
                _context.HoSoHocViens.Remove(hv);
                await _context.SaveChangesAsync();
            }
        }
        public async Task<TaiKhoan?> GetByUsernameAsync(string username)
        {
            return await _context.TaiKhoans
                .Include(x => x.Role)   // 🔥 BẮT BUỘC
                .FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task<HoSoHocVien?> GetStudentByEmailAsync(string email)
        {
            // Truy vấn bảng HoSoHocViens tìm dòng có Email trùng khớp
            return await _context.HoSoHocViens
                                 .FirstOrDefaultAsync(h => h.Email == email);
        }

        public async Task<HoSoNhanVien?> GetStaffByEmailAsync(string email)
        {
            // Truy vấn bảng HoSoNhanViens tìm dòng có Email trùng khớp
            return await _context.HoSoNhanViens
                                 .FirstOrDefaultAsync(n => n.Email == email);
        }
    }
}