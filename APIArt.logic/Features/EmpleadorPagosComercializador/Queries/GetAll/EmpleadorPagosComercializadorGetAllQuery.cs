using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.EmpleadorPagosComercializador.Queries.GetAll;

public class EmpleadorPagosComercializadorGetAllQuery : IRequest<Pagination<VEmpleadorPagosComercializador>>, IPagination
{
    public int? Periodo { get; set; }

    public string? ComercializadoresInternos { get; set; }    

    public string? OrderBy { get; set; }

    // Paginación
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
