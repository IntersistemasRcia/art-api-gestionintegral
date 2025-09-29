using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRAR.Queries.GetByCUIT;

public class FormRARGetBySpecsQuery : IRequest<Pagination<FormularioRARVm>>
{
    public FormRARGetBySpecsQuery()
    {
    }    

    public double? CUIT { get; set; }

    public DateTime? FechaPresentacion { get; set; }

    public int? RefEstablecimientoId { get; set; }

    // Paginación
    public int? PageIndex { get; set; } = 1; // Por defecto, primera página
    public int? PageSize { get; set; } = 25;

    // Order
    public string? OrderBy { get; set; }
}
