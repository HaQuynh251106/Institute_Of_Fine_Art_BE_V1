using Institute_Of_Fine_Art_BE.Models;

namespace Institute_Of_Fine_Art_BE.Repositories
{
    public interface ICuocThiRepository
    {
        // Định nghĩa một hàm bất đồng bộ (async) để lấy danh sách cuộc thi
        Task<IEnumerable<CuocThi>> LayDanhSachCuocThiSapToiAsync();
    }
}