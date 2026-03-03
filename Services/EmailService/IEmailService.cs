namespace Institute_Of_Fine_Art_BE.Services
{
    public interface IEmailService
    {
        Task SendInvoiceEmailAsync(string toEmail, string customerName, string artworkName, decimal price);
    }
}