using APIArt.core.Models.Common;

namespace APIArt.core.Features.RefEmpleadores;

public class RefEmpleadorVm : BaseModel
{
    public double? Cuit { get; set; }

    public double? CuilFirmante1 { get; set; }

    public string? Nombre1 { get; set; }

    public double? CuilFirmante2 { get; set; }

    public string? Nombre2 { get; set; }

    public string? Comentario { get; set; }

    public int? PolizaNro { get; set; }

    public int? Ciiu { get; set; }

    public DateTime? NotificacionRgrl { get; set; }

    public int? Ciiusec1 { get; set; }

    public int? Ciiusec2 { get; set; }

    public byte? GrupoCiiu { get; set; }

    public DateOnly? VigenciaDesde { get; set; }

    public DateOnly? VigenciaHasta { get; set; }

    public int? ContratoNro { get; set; }
}
