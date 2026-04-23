using core.Contracts;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.EmpleadorPagosComercializador.Queries.GetAll;

public class EmpleadorPagosComercializadorGetAllQuery : IRequest<Pagination<VEmpleadorPagosComercializador>>, IPagination
{
    public int? Periodo { get; set; }

    public string? ComercializadoresInternos { get; set; }    

    public string? OrderBy { get; set; }

    // Paginación
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
