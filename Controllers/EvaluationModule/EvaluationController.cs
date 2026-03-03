using Microsoft.AspNetCore.Mvc;
using Institute_Of_Fine_Art_BE.Services;
using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;

namespace Institute_Of_Fine_Art_BE.Controllers.EvaluationModule
{
    [ApiController]
    [Route("api/[controller]")]
    public class EvaluationController : ControllerBase
    {
        private readonly IEvaluationService _evaluationService;

        public EvaluationController(IEvaluationService evaluationService)
        {
            _evaluationService = evaluationService;
        }

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitEvaluation(EvaluationRequest request)
        {
            var result = await _evaluationService.SubmitEvaluation(request);
            return Ok(result);
        }
    }
}