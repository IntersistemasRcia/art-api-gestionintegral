using MediatR;

namespace core.Features.SRTAsociados.Commands.Baja;

public class SRTComercializadorAsociadosBajaCommand : IRequest<SRTComercializadorAsociadoResponse>
{
    public int Id { get; set; }
}
