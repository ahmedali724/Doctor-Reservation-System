using System.Net;
using System.Net.Mail;

namespace Doctor_Reservation_System.Services
{
    public class EmailService
    {
        private readonly IConfiguration config;

        public EmailService(IConfiguration config)
        {
            this.config = config;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var emailConfig = config.GetSection("EmailSettings");

            var client = new SmtpClient(emailConfig["Host"], int.Parse(emailConfig["Port"]))
            {
                Credentials = new NetworkCredential(
                    emailConfig["Email"],
                    emailConfig["Password"]
                ),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(emailConfig["Email"]),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(to);

            await client.SendMailAsync(mailMessage);
        }
    }
}
