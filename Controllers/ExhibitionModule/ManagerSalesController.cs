using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.ExhibitionModule
{
    [Route("api/manager/sales")]
    [ApiController]
    // [Authorize(Roles = "Manager")] // Tương lai có thể mở khóa để bảo mật
    public class ManagerSalesController : ControllerBase
    {
        private readonly ISalesRepository _salesRepo;

        public ManagerSalesController(ISalesRepository salesRepo)
        {
            _salesRepo = salesRepo;
        }

        // API XEM LỊCH SỬ GIAO DỊCH
        [HttpGet]
        public async Task<IActionResult> GetSalesHistory()
        {
            var data = await _salesRepo.GetSaleTransactionsAsync();
            return Ok(data);
        }
    }
}