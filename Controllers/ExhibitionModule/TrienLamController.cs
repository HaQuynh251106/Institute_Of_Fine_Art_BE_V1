using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.ExhibitionModule
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrienLamController : ControllerBase
    {
        private readonly ITrienLamRepository _trienLamRepository;

        public TrienLamController(ITrienLamRepository trienLamRepository)
        {
            _trienLamRepository = trienLamRepository;
        }

        // =========================
        // GET ALL
        // =========================
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var trienLams = await _trienLamRepository.GetAllAsync();
            return Ok(trienLams);
        }

        // =========================
        // GET BY ID
        // =========================
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var trienLam = await _trienLamRepository.GetByIdAsync(id);

            if (trienLam == null)
                return NotFound($"Không tìm thấy triển lãm với id = {id}");

            return Ok(trienLam);
        }

        // =========================
        // CREATE
        // =========================
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TrienLam trienLam)
        {
            var created = await _trienLamRepository.CreateAsync(trienLam);
            return Ok(created);
        }

        // =========================
        // UPDATE
        // =========================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TrienLam trienLam)
        {
            if (id != trienLam.ExhibitionId)
                return BadRequest("Id không khớp");

            var updated = await _trienLamRepository.UpdateAsync(id, trienLam);

            if (updated == null)
                return NotFound($"Không tìm thấy triển lãm với id = {id}");

            return Ok(updated);
        }

        // =========================
        // DELETE
        // =========================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _trienLamRepository.DeleteAsync(id);

            if (!deleted)
                return NotFound($"Không tìm thấy triển lãm với id = {id}");

            return Ok("Xóa triển lãm thành công");
        }
    }
}