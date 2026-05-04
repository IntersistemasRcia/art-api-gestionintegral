using core.Contracts;
using core.Vms;
using MediatR;

namespace core.Features.EstablecimientosDeclarados.Queries.GetAll;

public class EstablecimientosDeclaradosGetAllQuery : IRequest<Pagination<EstablecimientoDeclaradoVm>>, IPagination
{
    public double Cuit { get; set; }

    public int? PresentacionId { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public string? DescripcionActividad { get; set; }

    public int? CantTrabEventualesProd { get; set; }

    public int? CantTrabEventualesAdmin { get; set; }

    public int? CantTrabPropiosProd { get; set; }

    public int? CantTrabPropiosAdmin { get; set; }

    public string? Mail { get; set; }

    public string? Telefono { get; set; }

    public double? CuilContacto { get; set; }

    public byte? PermitidoFumar { get; set; }

    public byte? LugaresCerradosParaFumar { get; set; }

    public string? Order { get; set; }

    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;

    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
