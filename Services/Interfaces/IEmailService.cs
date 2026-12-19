using Gym_Project.MailHelpers;

namespace Gym_Project.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(Email email);
    }
}
