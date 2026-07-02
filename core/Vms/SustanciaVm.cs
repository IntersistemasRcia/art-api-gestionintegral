using core.Models.Common;

namespace core.Vms;

public class SustanciaVm : BaseModel
{
    public int? PresentacionInterno { get; set; }

    public double? EmpleadorCUIT { get; set; }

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
