using Microsoft.AspNetCore.Identity.UI.Services;

namespace ProjectTrackerPro.Services
{
    public class EmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            // No-op (dummy email sender for development)
            return Task.CompletedTask;
        }
    }
}