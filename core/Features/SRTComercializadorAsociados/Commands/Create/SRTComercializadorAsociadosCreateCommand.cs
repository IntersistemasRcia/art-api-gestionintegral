using MediatR;

namespace core.Features.SRTAsociados.Commands.Create;

public class SRTComercializadorAsociadosCreateCommand : IRequest<SRTComercializadorAsociadoResponse>
{
    public int SRTComercializadorInterno { get; set; }

    public string? Tipo { get; set; }

    public int AsociadoId { get; set; }

    //public DateTime? FechaBaja { get; set; }
}
