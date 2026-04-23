using core.Models.Common;

namespace core.Models.SRT;

public class SRTPolizaHistorial : AuditableModel
{
    public int SRTPolizaInterno { get; set; }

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

    public int? SRTComercializadorInterno { get; set; }

    //public SRTComercializador? SRTComercializador { get; set; }

    public int? FirmanteEmpleadorInterno { get; set; }

    //public SrtfirmantePoliza? FirmanteEmpleador { get; set; }

    public int? FirmanteArtinterno { get; set; }

    //public SrtfirmantePoliza? FirmanteArt { get; set; }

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

    public int SRTComercializadorAsociadoInterno { get; set; }

    //public SRTComercializadorAsociado? SRTComercializadorAsociado { get; set; }
}
