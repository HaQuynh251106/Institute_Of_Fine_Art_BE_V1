using MailKit.Net.Smtp;
using MimeKit;

namespace Institute_Of_Fine_Art_BE.Services
{
    public class EmailService : IEmailService
    {
        public async Task SendInvoiceEmailAsync(string toEmail, string customerName, string artworkName, decimal price)
        {
            var email = new MimeMessage();

            // 1. Điền Email của bạn (Email gửi đi)
            email.From.Add(new MailboxAddress("Học Viện Mỹ Thuật", "haqqquynh251106@gmail.com"));

            // 2. Email người nhận (Khách hàng)
            email.To.Add(new MailboxAddress(customerName, toEmail));

            // 3. Tiêu đề Email
            email.Subject = "Xác nhận đặt mua tác phẩm nghệ thuật thành công!";

            // 4. Nội dung Email (Viết bằng HTML cho đẹp)
            var builder = new BodyBuilder();
            builder.HtmlBody = $@"
                <div style='font-family: Arial; padding: 20px; border: 1px solid #ddd;'>
                    <h2 style='color: #2e6c80;'>Cảm ơn bạn đã mua tranh tại Học Viện Mỹ Thuật!</h2>
                    <p>Xin chào <strong>{customerName}</strong>,</p>
                    <p>Hệ thống đã ghi nhận thanh toán của bạn cho tác phẩm:</p>
                    <h3 style='color: #d9534f;'>{artworkName}</h3>
                    <p>Tổng tiền: <strong>{price:N0} VNĐ</strong></p>
                    <br>
                    <p>Tác phẩm sẽ được chuẩn bị và đóng gói. Vui lòng giữ email này làm biên lai xác nhận.</p>
                    <p>Trân trọng,<br>Ban Quản Trị Học Viện</p>
                </div>";

            email.Body = builder.ToMessageBody();

            // 5. Kết nối tới Server của Google để gửi mail
            using var smtp = new SmtpClient();
            try
            {
                await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);

                // THAY THẾ BẰNG EMAIL CỦA BẠN VÀ MẬT KHẨU ỨNG DỤNG (16 KÝ TỰ CÓ Ở BƯỚC 1)
                await smtp.AuthenticateAsync("haquynh251106@gmail.com", "ipferwcrnwfqvret");

                await smtp.SendAsync(email);
            }
            finally
            {
                await smtp.DisconnectAsync(true);
            }
        }
    }
}