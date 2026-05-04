using core.Vms;
using MediatR;

namespace core.Features.Sustancias.Commands.Create;

public class SustanciaCreateCommand : IRequest<SustanciaVm>
{
    public int PresentacionId { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public int? IdSustancia { get; set; }

    public string? NombreComercial { get; set; }

    public double? CantidadAnual { get; set; }

    public int? IdUnidadDeMedida { get; set; }

    public IReadOnlyList<UtilizacionVm>? Utilizaciones { get; set; }

    public IReadOnlyList<PuestoAfectadoVm>? PuestosAfectados { get; set; }

    public IReadOnlyList<EquipoRadiologicoVm>? EquiposRadiologicos { get; set; }

    public IReadOnlyList<ProveedorVm>? Proveedores { get; set; }

    public IReadOnlyList<CompradorVm>? Compradores { get; set; }

    public IReadOnlyList<EstudioAmbientalVm>? EstudiosAmbientalesEspecificos { get; set; }

    public IReadOnlyList<EstudioBiologicoVm>? EstudiosBiologicosEspecificos { get; set; }
}
