using Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs;

public interface IAwardRepository
{
    Task<IEnumerable<AwardedPrizeDTO>> GetAwardedPrizesByContestAsync(int contestId);
    Task<bool> AssignPrizeAsync(int studentId, int prizeId);
    Task<bool> DeleteAwardedPrizeAsync(int studentPrizeId);
}