namespace Institute_Of_Fine_Art_BE.DTOs.EvaluationDTOs
{
    public class AssignBoardDTO
    {
        public int ContestId { get; set; }

        // Danh sách các ID Giảng viên/Nhân viên được chọn từ React
        public List<int> StaffIds { get; set; } = new List<int>();

        // Mày có thể đổi mặc định thành 2 nếu muốn Manager chỉ phân công Staff
        public int RoleId { get; set; } = 2;
    }
}