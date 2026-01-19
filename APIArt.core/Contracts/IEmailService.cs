using static ArtApiGestionIntegral.core.Models.Email.EmailModels;

namespace ArtApiGestionIntegral.core.Contracts;

public interface IEmailService
{    Task SendEmailAsync(EmailMessage message, string? emailConfiguration = "EmailConfiguration");
}
