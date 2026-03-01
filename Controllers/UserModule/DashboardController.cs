using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.Models;
using Microsoft.EntityFrameworkCore;

namespace Institute_Of_Fine_Art_BE.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Manager,Staff")]   // ?? Ch? 2 role này
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary()
        {
            var totalStudents = await _context.HoSoHocViens.CountAsync();
            var totalStaff = await _context.HoSoNhanViens.CountAsync();
            var totalCompetitions = await _context.CuocThis.CountAsync();
            var totalExhibitions = await _context.TrienLams.CountAsync();

            return Ok(new
            {
                TotalStudents = totalStudents,
                TotalStaff = totalStaff,
                TotalCompetitions = totalCompetitions,
                TotalExhibitions = totalExhibitions
            });
        }
    }
}