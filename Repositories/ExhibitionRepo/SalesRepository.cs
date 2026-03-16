using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;
using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Microsoft.EntityFrameworkCore;

public class SalesRepository : ISalesRepository
{
    private readonly AppDbContext _context;
    public SalesRepository(AppDbContext context) { _context = context; }

    public async Task<string?> ProcessCheckoutAsync(CheckoutFormDTO dto)
    {
        var artwork = await _context.TacPhamTrienLams.FindAsync(dto.ExhibitionSubmissionId);
        if (artwork == null) return "Tranh không tồn tại.";
        if (artwork.IsSold == true) return "Tranh đã được bán.";

        var customer = await _context.KhachHangs.FirstOrDefaultAsync(c => c.Email == dto.Email);
        if (customer == null)
        {
            customer = new KhachHang { FullName = dto.FullName, Email = dto.Email, Phone = dto.Phone };
            _context.KhachHangs.Add(customer);
            await _context.SaveChangesAsync();
        }

        var sale = new GiaoDichBanHang
        {
            ExhibitionSubmissionId = dto.ExhibitionSubmissionId,
            CustomerId = customer.CustomerId,
            SaleDate = DateTime.Now,
            SalePrice = artwork.Price
        };

        artwork.IsSold = true;
        _context.GiaoDichBanHangs.Add(sale);
        _context.TacPhamTrienLams.Update(artwork);
        await _context.SaveChangesAsync();
        return null;
    }

    public async Task<IEnumerable<SaleOverviewDTO>> GetSalesOverviewAsync()
    {
        return await _context.TacPhamTrienLams
            .Include(t => t.Submission).ThenInclude(s => s.Student)
            .OrderByDescending(t => t.ExhibitionSubmissionId)
            .Select(t => new SaleOverviewDTO
            {
                ExhibitionSubmissionId = t.ExhibitionSubmissionId,
                ImagePath = t.Submission.ImagePath,
                StudentName = t.Submission.Student.FullName,
                Price = t.Price ?? 0,
                IsSold = t.IsSold ?? false,
                IsPaid = t.IsPaid ?? false,
                // Lấy data khách hàng thông qua Navigation Property
                CustomerName = _context.GiaoDichBanHangs
                    .Where(g => g.ExhibitionSubmissionId == t.ExhibitionSubmissionId)
                    .Select(g => g.Customer.FullName).FirstOrDefault(),
                CustomerEmail = _context.GiaoDichBanHangs
                    .Where(g => g.ExhibitionSubmissionId == t.ExhibitionSubmissionId)
                    .Select(g => g.Customer.Email).FirstOrDefault(),
                CustomerPhone = _context.GiaoDichBanHangs
                    .Where(g => g.ExhibitionSubmissionId == t.ExhibitionSubmissionId)
                    .Select(g => g.Customer.Phone).FirstOrDefault(),
                SalePrice = _context.GiaoDichBanHangs
                    .Where(g => g.ExhibitionSubmissionId == t.ExhibitionSubmissionId)
                    .Select(g => g.SalePrice).FirstOrDefault()
            }).ToListAsync();
    }

    public async Task<bool> UpdatePaymentStatusAsync(int id, bool status)
    {
        var art = await _context.TacPhamTrienLams.FindAsync(id);
        if (art == null) return false;
        art.IsPaid = status;
        return await _context.SaveChangesAsync() > 0;
    }
}