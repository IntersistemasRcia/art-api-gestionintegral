using core.Contracts;
using core.Vms;
using MediatR;

namespace core.Features.Trabajadores.Queries.GetAll;

public class TrabajadoresGetAllQuery : IRequest<Pagination<TrabajadorVm>>, IPagination
{
    public int? PresentacionId { get; set; }

    public double? Cuil { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public string? Order { get; set; }

    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;

    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
