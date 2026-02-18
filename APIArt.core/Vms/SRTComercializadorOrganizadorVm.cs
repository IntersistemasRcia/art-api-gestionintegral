namespace ArtApiGestionIntegral.core.Vms;

public class SRTComercializadorOrganizadorVm
{
    public int Interno { get; set; }

    public int SRTComercializadorGOrganizadorInterno { get; set; }

    public string? SRTComercializadorGOrganizadorDescripcion { get; set; }

    public string? Observaciones { get; set; }

    public long CUIL { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public int ReferenteDatosInterno { get; set; }

    public string? RazonSocial { get; set; }

    public DateTime? DeletedAt { get; set; }

    public string? DomicilioCalle { get; set; }

    public string? DomicilioNro { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioDpto { get; set; }

    public string? DomicilioEntreCalle1 { get; set; }

    public string? DomicilioEntreCalle2 { get; set; }

    public string? CodLocalidadSrt { get; set; }

    public int? CodLocalidadPostal { get; set; }

    public DateTime? FechaNacimiento { get; set; }
}
