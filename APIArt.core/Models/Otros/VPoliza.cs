using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public partial class VPoliza : BaseModel
{
    public double? Cuit { get; set; }

    public int? Numero { get; set; }

    public int? NumeroSolicitud { get; set; }

    public int? CodigoOperacion { get; set; }

    public int? CodigoMotivoSorteo { get; set; }

    public string? ReferenciaArt { get; set; }

    public int? Ciiu { get; set; }

    public double? CuotaResultante { get; set; }

    public int? CantTrabajadores { get; set; }

    public double? MasaSalarial { get; set; }

    public string? Bonificacion { get; set; }

    public string? ClausulaPenal { get; set; }

    public byte? UnicoEstablecimiento { get; set; }

    public byte? EsPrestadorMedico { get; set; }

    public int? RefEmpleadorInterno { get; set; }

    public int? SrtcomercializadorInterno { get; set; }

    public int? FirmanteEmpleadorInterno { get; set; }

    public int? FirmanteArtinterno { get; set; }

    public string? EmpleadorDenominacion { get; set; }

    public string? EmpleadorEmail { get; set; }

    public string? EmpleadorTelefono { get; set; }

    public string? EmpleadorMovil { get; set; }

    public string? EmpleadorDomicilioCalle { get; set; }

    public string? EmpleadorDomicilioAltura { get; set; }

    public string? EmpleadorDomicilioPiso { get; set; }

    public string? EmpleadorDomicilioDepto { get; set; }

    public short? EmpleadorDomicilioCp { get; set; }

    public int? EmpleadorDomicilioLocalidadCodigo { get; set; }

    public string? EmpleadorDomicilioLocalidadDescripcion { get; set; }

    public int? EmpleadorDomicilioProvinciaCodigo { get; set; }

    public string? EmpleadorDomicilioProvinciaDescripcion { get; set; }

    public int? EstadoCodigo { get; set; }

    public DateTime? EstadoFecha { get; set; }

    public byte? AlicuotaPagoIlt { get; set; }

    public double? AlicuotaSumaFija { get; set; }

    public double? AlicuotaCuotaVariable { get; set; }

    public byte? AlicuotaNivel { get; set; }

    public double? AlicuotaFfe { get; set; }

    public DateOnly? VigenciaDesde { get; set; }

    public DateOnly? VigenciaHasta { get; set; }

    public int? MovimientoCodigoOperacion { get; set; }

    public DateTime? MovimientoFecha { get; set; }

    public int? MovimientoPdmId { get; set; }

    public byte[]? Archivo { get; set; }

    public string? ArchivoBase64 { get; set; }

    public int? DiasParaVencimiento { get; set; }

    public double? ComercializadorCuil { get; set; }

    public string? ComercializadorMatricula { get; set; }

    public string? ComercializadorEmail { get; set; }

    public string? ComercializadorTelefono { get; set; }

    public string? ComercializadorMovil { get; set; }

    public string? ComercializadorReferenteRazonSocial { get; set; }

    public double? FirmanteArtCuil { get; set; }

    public string? FirmanteArtDenominacion { get; set; }

    public double? FirmanteEmpleadorCuil { get; set; }

    public string? FirmanteEmpleadorDenominacion { get; set; }

    public int ComercializadorOrganizadorInterno { get; set; }

    public string? ComercializadorOrganizadorDescripcion { get; set; }

    public int ComercializadorGOrganizadorInterno { get; set; }

    public string? ComercializadorGOrganizadorDescripcion { get; set; }
}
