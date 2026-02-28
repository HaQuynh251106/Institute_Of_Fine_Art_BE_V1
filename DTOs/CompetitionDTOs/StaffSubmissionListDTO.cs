namespace Institute_Of_Fine_Art_BE.DTOs.CompetitionDTOs
{
    public class StaffSubmissionListDTO
    {
        public int SubmissionId { get; set; }
        public string StudentName { get; set; } // Móc từ bảng HoSoHocVien
        public string ImagePath { get; set; }
        public DateTime SubmitDate { get; set; }
        public bool IsLate { get; set; }
    }
}