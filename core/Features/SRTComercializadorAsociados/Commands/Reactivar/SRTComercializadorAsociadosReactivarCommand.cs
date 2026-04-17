using MediatR;

namespace core.Features.SRTAsociados.Commands.Reactivar;

public class SRTComercializadorAsociadosReactivarCommand : IRequest<SRTComercializadorAsociadoResponse>
{
    public int Id { get; set; }
}
