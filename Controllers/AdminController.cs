using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        [HttpGet]
        public IActionResult Test()
        {
            return Ok("Admin API is working");
        }
    }
}