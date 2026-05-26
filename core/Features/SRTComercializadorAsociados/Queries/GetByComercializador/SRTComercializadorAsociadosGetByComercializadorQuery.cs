using core.Features.SRTAsociados;
using MediatR;

namespace core.Features.SRTComercializadorAsociados.Queries.GetByComercializador;

public class SRTComercializadorAsociadosGetByComercializadorQuery : IRequest<IReadOnlyList<SRTComercializadorAsociadoResponse>>
{
    public int? SRTComercializadorInterno { get; set; }

    public bool? IncluirInactivos { get; set; } = false;

    public long? CUIL { get; set; }
}
