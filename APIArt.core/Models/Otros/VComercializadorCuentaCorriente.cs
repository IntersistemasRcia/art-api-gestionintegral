using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VComercializadorCuentaCorriente
{
    public int Interno { get; set; }

    public int SrtcomercializadorInterno { get; set; }

    public DateOnly? Fecha { get; set; }

    public int? Periodo { get; set; }

    public string Origen { get; set; } = null!;

    public int? PolizaNumero { get; set; }

    public double? EmpleadorCuit { get; set; }

    public string? RazonSocial { get; set; }

    public double? Monto { get; set; }

    public double? Comision { get; set; }

    public double? ServiciosAdicionales { get; set; }

    public double? Iva { get; set; }

    public double? TotalSinIva { get; set; }

    public double? TotalConIva { get; set; }
}
