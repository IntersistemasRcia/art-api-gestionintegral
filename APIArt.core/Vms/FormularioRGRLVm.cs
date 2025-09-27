using APIArt.core.Models.FormulariosRGRL;

namespace APIArt.core.Vms;

public class FormularioRGRLVm
{
    public int Interno { get; set; }

    public double CUIT { get; set; }

    public string? RazonSocial { get; set; }

    public string? Direccion { get; set; }

    public string? Descripcion { get; set; }

    public string? Estado { get; set; }

    public DateTime CreacionFechaHora { get; set; }

    public DateTime? CompletadoFechaHora { get; set; }

    public int InternoFormulario { get; set; }

    public int InternoEstablecimiento { get; set; }

    public DateTime? FechaSRT { get; set; }

    public List<RespuestaCuestionarioVm>? RespuestasCuestionario { get; set; } = new();

    public List<RespuestaGremioVm>? RespuestasGremio { get; set; } = new();

    public List<RespuestaContratistaVm>? RespuestasContratista { get; set; } = new();

    public List<RespuestaResponsableVm>? RespuestasResponsable { get; set; } = new();
}
