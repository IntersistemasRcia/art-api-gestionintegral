using core.Contracts;
using core.Vms;
using MediatR;

namespace core.Features.FormulariosRGRL.Queries.GetBySpecs.v0;

public class FormRGRLGetBySpecsQuery : IRequest<Pagination<FormularioRGRLVm>>, IPagination
{
    public FormRGRLGetBySpecsQuery()
    {
    }

    public double? CUIT { get; set; }

    public bool? SoloCompletados { get; set; } = false;

    // Paginación
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    // Order
    public string? OrderBy { get; set; }
}
