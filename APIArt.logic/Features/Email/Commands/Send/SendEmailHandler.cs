using ArtApiGestionIntegral.core.Contracts;
using MediatR;
using Microsoft.Extensions.Configuration;
using static ArtApiGestionIntegral.core.Models.Email.EmailModels;

namespace ArtApiGestionIntegral.logic.Features.Email.Commands.Send;

public class SendEmailHandler : IRequestHandler<SendEmailCommand, bool>
{
    private readonly IEmailService _emailService;
    private readonly IConfiguration _config;

    public SendEmailHandler(IConfiguration config, IEmailService emailService)
    {
        _config = config;
        _emailService = emailService;
    }

    public async Task<bool> Handle(SendEmailCommand request, CancellationToken cancellationToken)
    {
        var message = new EmailMessage(request.To, request.Cuerpo, request.Attachments);

        try
        {
            await _emailService.SendEmailAsync(message, "ConsultaReclamoEmailConfiguration");
            return true;
        }
        catch
        {
            return false;
        }
    }
}
