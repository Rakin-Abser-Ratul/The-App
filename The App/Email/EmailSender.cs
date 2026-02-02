namespace The_App.Email
{
    using Microsoft.AspNetCore.Identity;
    using Microsoft.AspNetCore.Identity.UI.Services;
    using System.Net;
    using System.Net.Mail;

    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _config;

        public EmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var mailSettings = _config.GetSection("EmailSettings");

            using (var client = new SmtpClient(mailSettings["Host"], int.Parse(mailSettings["Port"])))
            {
                client.Credentials = new NetworkCredential(mailSettings["SenderEmail"], mailSettings["Password"]);
                client.EnableSsl = bool.Parse(mailSettings["EnableSSL"]);

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(mailSettings["SenderEmail"], mailSettings["SenderName"]),
                    Subject = subject,
                    Body = htmlMessage,
                    IsBodyHtml = true
                };

                mailMessage.To.Add(email);
                await client.SendMailAsync(mailMessage);
            }
        }
    }
}
