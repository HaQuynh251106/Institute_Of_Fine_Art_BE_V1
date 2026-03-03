using Institute_Of_Fine_Art_BE.Models;
using Institute_Of_Fine_Art_BE.Repositories.ExhibitionRepo;
using Microsoft.AspNetCore.Mvc;

namespace Institute_Of_Fine_Art_BE.Controllers.ExhibitionModule
{
    [ApiController]
    [Route("api/[controller]")]
    public class TacPhamTrienLamController : ControllerBase
    {
        private readonly ITacPhamTrienLamRepository _repository;

        public TacPhamTrienLamController(ITacPhamTrienLamRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _repository.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _repository.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("trienlam/{exhibitionId}")]
        public async Task<IActionResult> GetByTrienLam(int exhibitionId)
        {
            return Ok(await _repository.GetByTrienLamIdAsync(exhibitionId));
        }

        [HttpPost]
        public async Task<IActionResult> Create(TacPhamTrienLam tacPham)
        {
            return Ok(await _repository.CreateAsync(tacPham));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TacPhamTrienLam tacPham)
        {
            var updated = await _repository.UpdateAsync(id, tacPham);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _repository.DeleteAsync(id);
            if (!success)
                return NotFound();

            return Ok("Deleted successfully");
        }
    }
}