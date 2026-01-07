using APIArt.core.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace APIArt.core.Models.Denuncias;

public partial class DenunciaInstanciaImagen : BaseModel
{
    public int? InternoDenInst { get; set; }

    public int? InternoRefDenImgTipo { get; set; }

    public string? ArchivoNombre { get; set; }

    public byte[]? Imagen { get; set; }

    [StringLength(50)]
    public string? TipoDocumentacion { get; set; }
}
