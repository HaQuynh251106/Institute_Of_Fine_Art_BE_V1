using Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs;
using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;
using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Repositories.CompetitionRepo
{
    public interface ISubmissionRepository
    {
        Task<BaiNop> SubmitArtworkAsync(BaiNop baiNop);
        Task<BaiNop> GetSubmissionByIdAsync(int id);
        Task UpdateSubmissionAsync(BaiNop baiNop);
        Task DeleteSubmissionAsync(BaiNop baiNop);
        Task<IEnumerable<SubmissionHistoryDTO>> GetStudentSubmissionHistoryAsync(int studentId);
        Task<IEnumerable<StaffSubmissionListDTO>> GetSubmissionsByContestIdAsync(int contestId);
        Task<IEnumerable<StaffGradingHistoryDTO>> GetStaffGradingHistoryAsync(int staffId);
    }

}