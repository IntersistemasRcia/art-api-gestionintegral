using core.Contracts;
using core.Vms;
using MediatR;

namespace core.Features.FormulariosRAR.Queries.GetBySpecs.v0;

public class FormRARGetBySpecsQuery : IRequest<Pagination<FormularioRARVm>>, IPagination
{
    public FormRARGetBySpecsQuery()
    {
    }    

    public double? CUIT { get; set; }

    public DateTime? FechaPresentacion { get; set; }

    public int? RefEstablecimientoId { get; set; }

    // Paginación (implementa IPagination)
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    // Order
    public string? OrderBy { get; set; }
}
