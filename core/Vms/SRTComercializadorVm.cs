using System.Text.Json.Serialization;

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

    public int SRT { get; set; }    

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

    public List<SRTComercializadorAsociadoVm> ComercializadorAsociados { get; set; } = [];
}

public class SRTComercializadorAsociadoVm
{
    public string? Tipo { get; set; }

    public int AsociadoId { get; set; }

    public string? Descripcion { get; set; }

    public int Interno { get; set; }

    public long CUIL { get; set; }

    public string? RazonSocial { get; set; }

    [JsonIgnore]
    public DateTime? FechaBaja { get; set; }

    [JsonIgnore]
    public DateTime? DeletedAt { get; set; }

    public List<int> SRTComercializadoresInternos {  get; set; } = [];
}