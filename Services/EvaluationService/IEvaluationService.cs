using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Services
{
    public interface IEvaluationService
    {
        Task<string> SubmitEvaluation(EvaluationRequest request);
    }
}