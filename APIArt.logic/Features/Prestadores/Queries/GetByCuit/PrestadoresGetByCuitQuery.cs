using APIArt.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.Prestadores.Queries.GetByCuit;

public class PrestadoresGetByCuitQuery : IRequest<PrestadorVm>
{
    public long CUIT { get; set; }
}
