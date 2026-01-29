using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Vms;
using MediatR;


namespace ArtApiGestionIntegral.logic.Features.ComercializadoresPeriodosPagos.Queries.GetAll;

public class ComercializadoresPeriodosPagosGetAllQuery : IRequest<Pagination<VComercializadorPeriodosPago>>, IPagination
{
    public string? ComercializadoresInternos { get; set; }    

    public string? OrderBy { get; set; }

    // Paginación
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
