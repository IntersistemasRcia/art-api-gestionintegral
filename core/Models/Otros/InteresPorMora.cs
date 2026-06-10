using core.Models.Common;
using Microsoft.EntityFrameworkCore;

namespace core.Models.Otros;

public class InteresPorMora : AuditableModel
{
    public DateTime? FechaDesde { get; set; }
    public DateTime? FechaHasta { get; set; }

    [Precision(10, 6)]
    public decimal? InteresMensual { get; set; }

    [Precision(10, 6)]
    public decimal? InteresDiario { get; set; }

    public string? Norma { get; set; }
}
