using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VEmpleadorDdjj202409231744
{
    public int Interno { get; set; }

    public double? Cuit { get; set; }

    public int? Periodo { get; set; }

    public string? Presentacion { get; set; }

    public int? CantidadTrabajadores { get; set; }

    public double? MasaSalarial { get; set; }

    public double? AlicuotaFijaVigenteTrabajador { get; set; }

    public double? AlicuotaVariableVigenteSobreMasaSalarial { get; set; }

    public double? AlicuotaFijaDeclaradaTrabajador { get; set; }

    public double? AlicuotaVariableDeclaradaMasaSalarial { get; set; }

    public double? Ffep { get; set; }

    public double? TotalDevengadoFfep { get; set; }

    public double? TotalPagadoFfep { get; set; }

    public double? TotalCuota { get; set; }

    public double? TotalInteresesMora { get; set; }

    public double? TotalPagadoCuota { get; set; }

    public double? TotalPagadoIntereses { get; set; }

    public double? Saldo { get; set; }

    public double? SaldoAcumulado { get; set; }

    public string OrigenDdjj { get; set; } = null!;

    public double? PrimaApagar { get; set; }

    public bool? EsPresunta { get; set; }
}
