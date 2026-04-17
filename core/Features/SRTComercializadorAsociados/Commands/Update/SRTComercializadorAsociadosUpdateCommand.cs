using MediatR;

namespace core.Features.SRTAsociados.Commands.Update;

public class SRTComercializadorAsociadosUpdateCommand : IRequest<SRTComercializadorAsociadoResponse>
{
    public int Id { get; set; }

    public int SRTComercializadorInterno { get; set; }

    public string? Tipo { get; set; }

    public int AsociadoId { get; set; }
}
