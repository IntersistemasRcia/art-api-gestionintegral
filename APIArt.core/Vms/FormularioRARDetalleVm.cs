namespace APIArt.core.Vms;

public class FormularioRARDetalleVm
{
    public int InternoFormulariosRar { get; set; }

    public double CUIL { get; set; }

    public string? Nombre { get; set; } = null!;

    public string? SectorTarea { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public byte HorasExposicion { get; set; }

    public DateTime? FechaUltimoExamenMedico { get; set; }

    public int? CodigoAgente { get; set; }

    public string? DescripcionAgente { get; set; }

    public DateTime? FechaInicioExposicion { get; set; }

    public DateTime? FechaFinExposicion { get; set; }
}
