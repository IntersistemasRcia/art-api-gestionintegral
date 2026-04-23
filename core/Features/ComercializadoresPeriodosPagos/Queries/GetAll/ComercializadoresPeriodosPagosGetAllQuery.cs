using core.Contracts;
using core.Models;
using core.Vms;
using MediatR;


namespace core.Features.ComercializadoresPeriodosPagos.Queries.GetAll;

public class ComercializadoresPeriodosPagosGetAllQuery : IRequest<Pagination<VComercializadorPeriodosPago>>, IPagination
{
    public string? ComercializadoresInternos { get; set; }    

    public string? OrderBy { get; set; }

    // Paginación
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
