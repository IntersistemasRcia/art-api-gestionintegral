namespace ArtApiGestionIntegral.core.Vms;

public class SRTComercializadorGOrganizadorVm
{
    public int Interno { get; set; }

    public string? Descripcion { get; set; }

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
