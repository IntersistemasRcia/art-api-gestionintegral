using APIArt.core.Contracts;
using APIArt.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.EmpleadorTrabajadores.Queries.GetByCUIT;

public class EmpleadorTrabajadoresGetByCUITQuery : IRequest<Pagination<EmpleadorTrabajadorVm>>, IPagination
{
    public double CUIL { get; set; }

    public long Perido { get; set; }

    // Paginación (implementa IPagination)
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
