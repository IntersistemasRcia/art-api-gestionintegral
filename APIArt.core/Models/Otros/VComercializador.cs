using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public partial class VComercializador : BaseModel
{
    public double? Cuil { get; set; }

    public string? Matricula { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public string? Movil { get; set; }

    public int? ReferenteDatosInterno { get; set; }

    public string? CanalInterviniente { get; set; }

    public DateOnly? InicioFecha { get; set; }

    public DateOnly? BajaFecha { get; set; }

    public double? Comision { get; set; }

    public byte? AplicaIva { get; set; }

    public double? ServiciosAdicionales { get; set; }

    public string? ReferenteTipoDocumento { get; set; }

    public double? ReferenteNroDocumento { get; set; }

    public string? ReferenteRazonSocial { get; set; }

    public string? ReferenteEstadoClave { get; set; }

    public int? ReferenteFechaNacimiento { get; set; }

    public string? ReferenteDomicilioCalle { get; set; }

    public string? ReferenteDomicilioNro { get; set; }

    public string? ReferenteDomicilioPiso { get; set; }

    public string? ReferenteDomicilioDpto { get; set; }

    public string? ReferenteDomicilioEntreCalle1 { get; set; }

    public string? ReferenteDomicilioEntreCalle2 { get; set; }

    public string? ReferenteCodLocalidadSrt { get; set; }

    public int? ReferenteCodLocalidadPostal { get; set; }

    public string? ReferenteTelefonos { get; set; }

    public string? ReferenteEmail { get; set; }

    public string? ReferenteActividadPrincipal { get; set; }

    public int? ReferenteIdActividadPrincipal { get; set; }

    public double? ReferenteIdPersona { get; set; }

    public string? ReferenteTipoPersona { get; set; }

    public string? ReferenteTipoClave { get; set; }

    public int? ReferenteSrtlocalidadInterno { get; set; }

    public int ComercializadorOrganizadorInterno { get; set; }

    public string? ComercializadorOrganizadorDescripcion { get; set; }

    public int ComercializadorGOrganizadorInterno { get; set; }

    public string? ComercializadorGOrganizadorDescripcion { get; set; }

    public DateTime? DeletedAt { get; set; }
}
