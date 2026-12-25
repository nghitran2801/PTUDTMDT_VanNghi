using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace _87242020355_TranNgocVanNghi.Extension
{
    public class EmailServiceNew
    {
        private readonly IConfiguration _configuration;

        public EmailServiceNew(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<(bool Success, string Message)> SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            var fromAddress = _configuration["Email:Address"];
            var appPassword = _configuration["Email:AppPassword"];

            if (string.IsNullOrWhiteSpace(fromAddress)
                || string.IsNullOrWhiteSpace(appPassword)
                || fromAddress.Contains("your-email@gmail.com", StringComparison.OrdinalIgnoreCase)
                || appPassword.Contains("xxxx", StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Chưa cấu hình Email:Address và Email:AppPassword (16 ký tự) trong appsettings.json nên chưa gửi email thực tế.");
            }

            try
            {
                using var message = new MailMessage
                {
                    From = new MailAddress(fromAddress, "Trần Ngọc Vân Nghi 87242020355 - UEH", Encoding.UTF8),
                    Subject = subject,
                    SubjectEncoding = Encoding.UTF8,
                    Body = htmlBody,
                    BodyEncoding = Encoding.UTF8,
                    IsBodyHtml = true
                };

                message.To.Add(toEmail);

                using var smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    UseDefaultCredentials = false,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    Credentials = new NetworkCredential(fromAddress, appPassword.Replace(" ", string.Empty))
                };

                await smtpClient.SendMailAsync(message);
                return (true, $"Đã gửi email xác nhận đơn hàng đến {toEmail}.");
            }
            catch (Exception ex)
            {
                return (false, $"Đơn hàng đã lưu thành công nhưng gửi email thất bại: {ex.Message}");
            }
        }
    }
}
