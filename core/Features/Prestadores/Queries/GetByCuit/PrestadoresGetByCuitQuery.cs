using core.Vms;
using MediatR;

namespace core.Features.Prestadores.Queries.GetByCuit;

public class PrestadoresGetByCuitQuery : IRequest<PrestadorVm>
{
    public long CUIT { get; set; }
}
