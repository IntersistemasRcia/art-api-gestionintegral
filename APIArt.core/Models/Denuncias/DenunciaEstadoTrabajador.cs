using APIArt.core.Models.Common;
using System.ComponentModel.DataAnnotations;

namespace ArtApiGestionIntegral.core.Models.Denuncias;

public class DenunciaEstadoTrabajador : AuditableModel
{
    public int InternoDenuncia { get; set; }

    [StringLength(2)]
    public string? EstaConsciente { get; set; }

    [StringLength(100)]
    public string? Color { get; set; }

    [StringLength(2)]
    public string? Habla { get; set; }

    [StringLength(100)]
    public string? Gravedad { get; set; }

    [StringLength(2)]
    public string? Respira { get; set; }

    public string? Observaciones { get; set; }

    [StringLength(2)]
    public string? TieneHemorragia { get; set; }

    public string? ContextoDenuncia { get; set; }

    public string? VerificaContactoInicial { get; set; }

    public string? PrestadorTraslado { get; set; }
}
