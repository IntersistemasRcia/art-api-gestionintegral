namespace ArtApiGestionIntegral.core.Vms;

public class SRTPolizaAcotadoVm
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public int? Numero { get; set; }

    public int? NumeroSolicitud { get; set; }
    
    public int? RefEmpleadorInterno { get; set; }

    public int? SrtcomercializadorInterno { get; set; }

    public string? SRTComercializadorDenominacion { get; set; }    

    public string? EmpleadorDenominacion { get; set; }

    public int? EstadoCodigo { get; set; }

    public DateTime? EstadoFecha { get; set; }
    
    public DateOnly? VigenciaDesde { get; set; }

    public DateOnly? VigenciaHasta { get; set; }
    
    public double? ComercializadorCuil { get; set; }

    public string? ComercializadorMatricula { get; set; }

    public string? ComercializadorEmail { get; set; }

    public string? ComercializadorTelefono { get; set; }

    public string? ComercializadorMovil { get; set; }

    public string? ComercializadorReferenteRazonSocial { get; set; }

    public int? SRTComercializadorAsociadoInterno { get; set; }

    public string? SRTComercializadorAsociadoDescripcion { get; set; }
}
