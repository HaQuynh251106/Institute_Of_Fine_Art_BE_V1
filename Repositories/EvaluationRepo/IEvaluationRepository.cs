
﻿using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;

namespace Institute_Of_Fine_Art_BE.Repositories.EvaluationRepo
{
    public interface IEvaluationRepository
    {
        // Lấy danh sách bài nộp của 1 cuộc thi
        Task<IEnumerable<SubmissionToGradeDTO>> GetSubmissionsByContestAsync(int contestId);

        // Giám khảo nộp bảng chấm điểm
        Task<string?> SubmitEvaluationAsync(EvaluationCreateDTO dto);
        Task<IEnumerable<ContestResultDTO>> GetContestResultsAsync(int contestId);
        Task<string?> AwardPrizesAsync(int contestId);
    }
}