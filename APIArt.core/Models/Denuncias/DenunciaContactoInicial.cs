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

    public int CodLocalidad { get; set; }

    [StringLength(20)]
    public string? CodPostal { get; set; }

    [StringLength(200)]
    public string? Localidad { get; set; }

    [StringLength(200)]
    public string? DomicilioCalle { get; set; }

    [StringLength(50)]
    public string? DomicilioNumero { get; set; }

    [StringLength(50)]
    public string? DomicilioPiso { get; set; }

    [StringLength(50)]
    public string? DomicilioDepartamento { get; set; }

    [StringLength(200)]
    public string? DomicilioEntreCalle { get; set; }

    [StringLength(200)]
    public string? DomicilioYCalle { get; set; }
}
