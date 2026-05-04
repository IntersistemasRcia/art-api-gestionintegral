using core.Contracts;
using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Queries.GetAll;

public class PresentacionesGetAllQuery : IRequest<Pagination<PresentacionVm>>, IPagination
{
    public List<double?>? EmpleadorCuit { get; set; }

    public string? Order { get; set; }

    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;

    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
