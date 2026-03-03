using Institute_Of_Fine_Art_BE.Models;

public interface IEvaluationRepository
{
    Task AddAsync(DanhGia entity);
    Task<List<DanhGia>> GetByStudentId(int studentId);
    Task<List<object>> FilterByScore(double minScore);
}