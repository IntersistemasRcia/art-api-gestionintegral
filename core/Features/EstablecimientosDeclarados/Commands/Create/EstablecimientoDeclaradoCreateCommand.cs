using core.Vms;
using MediatR;

namespace core.Features.EstablecimientosDeclarados.Commands.Create;

public class EstablecimientoDeclaradoCreateCommand : IRequest<EstablecimientoDeclaradoVm>
{
    public double Cuit { get; set; }

    public int? PresentacionId { get; set; }

    public int? IdEstablecimientoDeclarado { get; set; }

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

    public IReadOnlyList<PuestoVm>? Puestos { get; set; }

    public IReadOnlyList<SectorVm>? Sectores { get; set; }

    public IReadOnlyList<ResponsableVm>? Responsables { get; set; }

    public IReadOnlyList<ContratistaVm>? Contratistas { get; set; }
}
