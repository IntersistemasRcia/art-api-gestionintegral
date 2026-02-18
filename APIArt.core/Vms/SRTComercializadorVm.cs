namespace ArtApiGestionIntegral.core.Vms;

public class SRTComercializadorVm
{
    public int Interno { get; set; }

    public double? Cuil { get; set; }

    public string? Matricula { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public string? Movil { get; set; }

    public int? ReferenteDatosInterno { get; set; }

    public string? ReferenteRazonSocial { get; set; }

    public string? CanalInterviniente { get; set; }

    public DateOnly? InicioFecha { get; set; }

    public DateOnly? BajaFecha { get; set; }

    public double? Comision { get; set; }

    public byte? AplicaIva { get; set; }

    public double? ServiciosAdicionales { get; set; }

    public int SRTComercializadorOrganizadorInterno { get; set; }

    public string? ComercializadorOrganizadorDescripcion { get; set; }

    public int SRTComercializadorGOrganizadorInterno { get; set; }

    public string? ComercializadorGOrganizadorDescripcion { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string? ReferenteDomicilioCalle { get; set; }

    public string? ReferenteDomicilioNro { get; set; }

    public string? ReferenteDomicilioPiso { get; set; }

    public string? ReferenteDomicilioDpto { get; set; }

    public string? ReferenteDomicilioEntreCalle1 { get; set; }

    public string? ReferenteDomicilioEntreCalle2 { get; set; }

    public string? ReferenteCodLocalidadSrt { get; set; }

    public int? ReferenteCodLocalidadPostal { get; set; }

    public DateTime? ReferenteFechaNacimiento { get; set; }
}
