using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo
{
    public class SalesRepository : ISalesRepository
    {
        private readonly AppDbContext _context;

        public SalesRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string?> ProcessCheckoutAsync(CheckoutFormDTO dto)
        {
            // 1. Kiểm tra xem bức tranh có tồn tại và còn bán không?
            var artwork = await _context.TacPhamTrienLams
                .FirstOrDefaultAsync(t => t.ExhibitionSubmissionId == dto.ExhibitionSubmissionId);

            if (artwork == null) return "Bức tranh không tồn tại trong triển lãm.";
            if (artwork.IsSold == true) return "Rất tiếc, bức tranh này vừa mới được bán cho người khác.";

            // 2. Xử lý thông tin Khách Hàng (Dựa vào Email để kiểm tra khách cũ/mới)
            var customer = await _context.KhachHangs
                .FirstOrDefaultAsync(c => c.Email == dto.Email);

            if (customer == null)
            {
                // Nếu là khách mới -> Tạo mới khách hàng
                customer = new KhachHang
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                    Phone = dto.Phone
                };
                _context.KhachHangs.Add(customer);

                // Phải SaveChanges ngay ở đây để SQL Server cấp cho khách này một cái CustomerId mới
                await _context.SaveChangesAsync();
            }

            // 3. Tạo Hóa đơn (Giao dịch bán hàng)
            var saleTransaction = new GiaoDichBanHang
            {
                ExhibitionSubmissionId = dto.ExhibitionSubmissionId,
                CustomerId = customer.CustomerId, // Lấy ID của khách (cũ hoặc mới)
                SaleDate = DateTime.Now,
                SalePrice = artwork.Price // Lấy đúng giá hiện tại của bức tranh
            };
            _context.GiaoDichBanHangs.Add(saleTransaction);

            // 4. Cập nhật trạng thái bức tranh thành "Đã bán"
            artwork.IsSold = true;
            _context.TacPhamTrienLams.Update(artwork);

            // Lưu toàn bộ giao dịch và trạng thái mới xuống Database
            await _context.SaveChangesAsync();

            return null; // Trả về null nghĩa là mọi thứ thành công 100%
        }
    }
}