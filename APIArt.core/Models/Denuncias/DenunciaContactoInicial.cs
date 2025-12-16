using APIArt.core.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace ArtApiGestionIntegral.core.Models.Denuncias;

public class DenunciaContactoInicial : AuditableModel
{
    public int InternoDenuncia { get; set; }

    [StringLength(100)]
    public string? Telefono { get; set; }

    [StringLength(200)]
    public string? ApellidoNombres { get; set; }

    [StringLength(100)]
    public string? RelacionConFamiliar { get; set; }

    [StringLength(100)]
    public string? TipoDenuncia { get; set; }

    [StringLength(100)]
    public string? TipoSiniestro { get; set; }
}
