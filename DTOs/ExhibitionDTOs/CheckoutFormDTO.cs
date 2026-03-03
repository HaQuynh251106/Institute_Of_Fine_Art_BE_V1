namespace Institute_Of_Fine_Art_BE.DTOs.ExhibitionDTOs
{
    public class CheckoutFormDTO
    {
        // ID của bức tranh khách muốn mua
        public int ExhibitionSubmissionId { get; set; }

        // Thông tin khách hàng điền vào form
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}