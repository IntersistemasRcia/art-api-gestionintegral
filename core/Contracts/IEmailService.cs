using core.Models.Email;

namespace ArtApiGestionIntegral.core.Contracts;

public interface IEmailService
{    Task SendEmailAsync(EmailMessage message, string? emailConfiguration = "EmailConfiguration");
}
