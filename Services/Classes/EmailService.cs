using Gym_Project.MailHelpers;
using Gym_Project.Services.Interfaces;
using MailKit;
using MailKit.Net.Smtp;
using MimeKit;

namespace Gym_Project.Services.Classes
{
    public class EmailService : IEmailService
    {
        public async Task SendEmailAsync(Email email)
        {
            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress("Gym System", "mustafamu7med@gmail.com"));
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };



            using var smtp = new SmtpClient();

            await smtp.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("mustafamu7med@gmail.com", "dsilwwplrhdsdclnsmm");
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);

        }
    }
}
