using APIArt.core.Contracts;
using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Denuncias.Queries.GetAll;

public class DenunciasGetAllQuery : IRequest<Pagination<DenunciaGetAllVm>>, IPagination
{
    public long? EmpCuit { get; set; }
    public string? Estado { get; set; }
    // Paginación (implementa IPagination)
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    public string? OrderBy { get; set; }
}
