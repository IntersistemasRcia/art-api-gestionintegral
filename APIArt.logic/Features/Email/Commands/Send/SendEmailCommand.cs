using MediatR;
using static ArtApiGestionIntegral.core.Models.Email.EmailModels;

namespace ArtApiGestionIntegral.logic.Features.Email.Commands.Send;

public class SendEmailCommand : IRequest<bool>
{
    public required List<string> To { get; set; }

    public List<string>? Cc { get; set; }

    public List<string>? Bcc { get; set; }

    public List<Base64Attachment>? Attachments { get; set; }

    //public string? Asunto { get; set; }

    public required string Cuerpo { get; set; }

    public string Seccion { get; set; } = "ConsultaReclamoEmailConfiguration";

    //public string? Pie { get; set; }
}


