using APIArt.core.Contracts;
using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRAR.Queries.GetByCUIT;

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
