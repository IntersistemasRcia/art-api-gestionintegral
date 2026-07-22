using core.Contracts;
using core.Vms;
using MediatR;

namespace core.Features.EmpleadorTrabajadores.Queries.GetByCUIT;

public class EmpleadorTrabajadoresGetByCUITQuery : IRequest<Pagination<EmpleadorTrabajadorVm>>, IPagination
{
    public double CUIL { get; set; }

    public List<long> Periodos { get; set; } = [];

    // Paginación (implementa IPagination)
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
