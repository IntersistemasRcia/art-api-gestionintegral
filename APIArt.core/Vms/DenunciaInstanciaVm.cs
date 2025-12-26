namespace ArtApiGestionIntegral.core.Vms;

public class DenunciaInstanciaVm
{
    public DateTime? FechaHora { get; set; }

    public string? TipoInstancia { get; set; }

    public string? Comentario { get; set; }

    public List<DenunciaInstanciaImagenVm> DenunciaInstanciaImagenes { get; set; } = new();
}
