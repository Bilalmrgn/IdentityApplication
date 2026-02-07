
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace IdentityApplication.Web.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public async Task SendResetPasswordEmail(string resetEmailLink, string ToEmail)
        {
            // ********** EMAİL GÖNDERMEK İÇİN GEREKENLER **********
            var host = _configuration["EmailSettings:Host"];
            var port = int.Parse(_configuration["EmailSettings:Port"]);
            var email = _configuration["EmailSettings:Email"];
            var password = _configuration["EmailSettings:Password"];

            //Smtp servisi oluşturman gerekir
            var smtpClient = new SmtpClient();
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            smtpClient.UseDefaultCredentials = false;
            smtpClient.Port = port;
            smtpClient.Credentials = new NetworkCredential(email, password);
            smtpClient.EnableSsl = true;

            //şimdi mesajımızı gönderebiliriz
            var mailMessage = new MailMessage();
            mailMessage.From = new MailAddress(email);
            mailMessage.To.Add(ToEmail);
            mailMessage.Subject = "buraya şifre sıfırlama linkinde gözükmesini istediğin yazı";
            mailMessage.Body = $"<h4>Şifrenizi yenilemek için aşağıdaki link e tıkalyınız.</h4>" +
                $"<p><a href='{resetEmailLink}' şifre yenileme link</a></p>";
            mailMessage.IsBodyHtml = true;
            await smtpClient.SendMailAsync(mailMessage);

            throw new NotImplementedException();
        }
    }
}
