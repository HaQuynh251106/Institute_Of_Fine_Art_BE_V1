using Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs;
using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Institute_Of_Fine_Art_BE.Services; // Thêm thư viện này
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.ExhibitionModule
{
    [Route("api/public/checkout")]
    [ApiController]
    public class GuestCheckoutController : ControllerBase
    {
        private readonly ISalesRepository _salesRepo;
        private readonly IEmailService _emailService; // Khai báo EmailService

        // Tiêm IEmailService vào Constructor
        public GuestCheckoutController(ISalesRepository salesRepo, IEmailService emailService)
        {
            _salesRepo = salesRepo;
            _emailService = emailService;
        }

        [HttpPost("buy-artwork")]
        public async Task<IActionResult> BuyArtwork([FromBody] CheckoutFormDTO dto)
        {
            var errorMessage = await _salesRepo.ProcessCheckoutAsync(dto);
            if (errorMessage != null) return BadRequest(new { message = errorMessage });

            // TODO: Ở bài thực tế, bạn sẽ lấy Tên tranh và Giá tiền từ DB ra để gửi mail.
            // Tạm thời để test xem mail có bay không, mình sẽ fix cứng tên tranh.
            string tenTranh = "Artwork code number " + dto.ExhibitionSubmissionId;
            decimal giaTien = 500000;

            // GỌI HÀM BẮN EMAIL TỰ ĐỘNG NGAY LẬP TỨC
            await _emailService.SendInvoiceEmailAsync(dto.Email, dto.FullName, tenTranh, giaTien);

            return Ok(new { message = "Congratulations! You have successfully purchased the artwork. Please check your email for the invoice." });
        }
    }
}