using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.ExhibitionModule
{
    [Route("api/staff/sales")] // Đổi thành staff cho khớp Frontend
    [ApiController]
    [Authorize(Roles = "Staff, Manager, Administrator")]
    public class ManagerSalesController : ControllerBase
    {
        private readonly ISalesRepository _salesRepo;
        public ManagerSalesController(ISalesRepository salesRepo) { _salesRepo = salesRepo; }

        [HttpGet]
        public async Task<IActionResult> GetSalesOverview()
        {
            var data = await _salesRepo.GetSalesOverviewAsync();
            return Ok(data);
        }

        // 🛑 BỔ SUNG: Nút "Trả tiền SV" gọi vào đây
        [HttpPut("payment/{id}")]
        public async Task<IActionResult> UpdatePayment(int id, [FromBody] PaymentUpdateModel model)
        {
            var result = await _salesRepo.UpdatePaymentStatusAsync(id, model.IsPaid);
            if (result) return Ok(new { message = "Cập nhật trạng thái thanh toán thành công!" });
            return BadRequest(new { message = "Không thể cập nhật." });
        }
    }

    public class PaymentUpdateModel { public bool IsPaid { get; set; } }
}