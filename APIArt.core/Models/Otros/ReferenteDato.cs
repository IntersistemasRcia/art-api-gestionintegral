using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public partial class ReferenteDato : BaseModel
{
    public double? CUIT { get; set; }

    public string? TipoDocumento { get; set; }

    public double? NroDocumento { get; set; }

    public string? RazonSocial { get; set; }

    public string? EstadoClave { get; set; }

    public int? FechaNacimiento { get; set; }

    public string? DomicilioCalle { get; set; }

    public string? DomicilioNro { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioDpto { get; set; }

    public string? DomicilioEntreCalle1 { get; set; }

    public string? DomicilioEntreCalle2 { get; set; }

    public string? CodLocalidadSrt { get; set; }

    public int? CodLocalidadPostal { get; set; }

    public string? Telefonos { get; set; }

    public string? Email { get; set; }

    public string? ActividadPrincipal { get; set; }

    public int? IdActividadPrincipal { get; set; }

    public double? IdPersona { get; set; }

    public string? TipoPersona { get; set; }

    public string? TipoClave { get; set; }

    public int? SrtlocalidadInterno { get; set; }

    public RefEmpleador? RefEmpleador { get; set; }
}
