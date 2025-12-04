using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public partial class RefEstablecimiento : BaseModel
{
    public double? CUIT { get; set; }

    public ReferenteDato? ReferenteDatos { get; set; }

    public short? NroSucursal { get; set; }

    public string? Nombre { get; set; }

    public string? DomicilioCalle { get; set; }

    public string? DomicilioNro { get; set; }

    public string? DomicilioPiso { get; set; }

    public string? DomicilioDpto { get; set; }

    public string? DomicilioEntreCalle1 { get; set; }

    public string? DomicilioEntreCalle2 { get; set; }

    public string? CodLocalidadSrt { get; set; }

    public int? CodLocalidadPostal { get; set; }

    public int? Superficie { get; set; }

    public int? CantTrabajadores { get; set; }

    public string? EstadoAccion { get; set; }

    public int? EstadoFecha { get; set; }

    public string? EstadoSituacion { get; set; }

    public byte? BajaMotivo { get; set; }

    public int? Codigo { get; set; }

    public int? Numero { get; set; }

    public short? Tipo { get; set; }

    public string? Descripcion { get; set; }

    public double? Latitud { get; set; }

    public double? Longitud { get; set; }

    public byte? EsPrincipal { get; set; }

    public byte? EsTemporal { get; set; }

    public int? TipoOrganismo { get; set; }

    public int? Organismo { get; set; }

    public int? Ciiu { get; set; }

    public int? Ciiu2 { get; set; }

    public string? Cpa { get; set; }

    public int? Cp { get; set; }

    public int? FechaBaja { get; set; }

    public int? CodEstabEmpresa { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public int? SRTLocalidadInterno { get; set; }

    public SRTLocalidad? SRTLocalidad { get; set; }

    public string? Vinculado { get; set; }
}
