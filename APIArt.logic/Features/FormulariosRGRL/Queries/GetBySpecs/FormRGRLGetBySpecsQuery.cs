using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;

public class FormRGRLGetBySpecsQuery : IRequest<Pagination<FormularioRGRLVm>>
{
    public FormRGRLGetBySpecsQuery()
    {
    }

    public double? CUIT { get; set; }

    // Paginación
    public int? PageIndex { get; set; } = 1; // Por defecto, primera página
    public int? PageSize { get; set; } = 25;

    // Order
    public string? OrderBy { get; set; }
}
