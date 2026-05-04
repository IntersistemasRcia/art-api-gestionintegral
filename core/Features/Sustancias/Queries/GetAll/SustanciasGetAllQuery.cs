using core.Contracts;
using core.Vms;
using MediatR;

namespace core.Features.Sustancias.Queries.GetAll;

public class SustanciasGetAllQuery : IRequest<Pagination<SustanciaVm>>, IPagination
{
    public int? PresentacionId { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public int? IdSustancia { get; set; }

    public string? NombreComercial { get; set; }

    public double? CantidadAnual { get; set; }

    public int? IdUnidadDeMedida { get; set; }

    public string? Order { get; set; }

    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;

    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
