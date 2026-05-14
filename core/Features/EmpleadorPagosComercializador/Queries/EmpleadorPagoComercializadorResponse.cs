namespace core.Features.EmpleadorPagosComercializador.Queries;

public class EmpleadorPagoComercializadorResponse
{
    public int Interno { get; set; }

    public int? SrtcomercializadorInterno { get; set; }

    public int? Periodo { get; set; }

    public double? Cuit { get; set; }

    public string? RazonSocial { get; set; }

    public int? Poliza { get; set; }

    public double? MontoPremio { get; set; }

    public double? MontoPrima { get; set; }

    public double? Comision { get; set; }

    public double? ServiciosAdicionales { get; set; }

    public double? Iva { get; set; }

    public double? TotalSinIva { get; set; }

    public double? TotalConIva { get; set; }
}
