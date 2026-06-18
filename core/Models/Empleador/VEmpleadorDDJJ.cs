using core.Models.Common;
namespace core.Models.Empleador;

public class VEmpleadorDDJJ : BaseModel
{
    public double CUIT { get; set; }
    public int? Periodo { get; set; }
    public string? Presentacion { get; set; }
    public int? CantidadTrabajadores { get; set; }
    public double? MasaSalarial { get; set; }
    public double? AlicuotaFijaVigenteTrabajador { get; set; }
    public double? AlicuotaVariableVigenteSobreMasaSalarial { get; set; }
    public double? AlicuotaFijaDeclaradaTrabajador { get; set; }
    public double? AlicuotaVariableDeclaradaMasaSalarial { get; set; }
    public double? FFEP { get; set; }
    public double? TotalDevengadoFFEP { get; set; }
    public double? TotalPagadoFFEP { get; set; }
    public double? TotalCuota { get; set; }
    public double? TotalInteresesMora { get; set; }
    public double? TotalPagadoCuota { get; set; }
    public double? TotalPagadoIntereses { get; set; }
    public double? Saldo { get; set; }
    public double? SaldoAcumulado { get; set; }
    public string? OrigenDDJJ { get; set; }
    public double? PrimaAPagar { get; set; }
    public bool? EsPresunta { get; set; }
}
