using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;

namespace Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo
{
    public interface ISalesRepository
    {
        // Hàm này trả về string để báo lỗi (nếu có), hoặc trả về null nếu thành công
        Task<string?> ProcessCheckoutAsync(CheckoutFormDTO dto);
        Task<IEnumerable<SaleOverviewDTO>> GetSalesOverviewAsync();
        Task<bool> UpdatePaymentStatusAsync(int id, bool status);

    }
}