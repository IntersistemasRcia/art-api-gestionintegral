using core.Contracts;
using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Queries.GetUltimos;

public class AvisosObraGetUltimosQuery : IRequest<IReadOnlyList<AvisoObraVm>>, IPagination
{
    public double[] Cuits { get; set; } = [];

    public short? ObraNumero { get; set; }

    public int? ObraSecuencia { get; set; }
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
