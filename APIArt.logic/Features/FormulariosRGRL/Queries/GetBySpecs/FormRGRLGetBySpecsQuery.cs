using APIArt.core.Contracts;
using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;

public class FormRGRLGetBySpecsQuery : IRequest<Pagination<FormularioRGRLVm>>, IPagination
{
    public FormRGRLGetBySpecsQuery()
    {
    }

    public double? CUIT { get; set; }

    // Paginación
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    // Order
    public string? OrderBy { get; set; }
}
