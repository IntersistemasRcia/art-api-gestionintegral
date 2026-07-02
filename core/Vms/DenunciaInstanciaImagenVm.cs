using System.ComponentModel.DataAnnotations;

namespace ArtApiGestionIntegral.core.Vms;

public class DenunciaInstanciaImagenVm
{
    public int Interno { get; set; }
    public int? InternoDenInst { get; set; }

    public int? InternoRefDenImgTipo { get; set; }

    public string? ArchivoNombre { get; set; }

    public string? Imagen { get; set; }

    [StringLength(50)]
    public string? TipoDocumentacion { get; set; }
}
