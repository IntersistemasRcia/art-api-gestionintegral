using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class PolizaCabecera
{
    public int Interno { get; set; }

    public int? PolizaNumero { get; set; }

    public int? PolizaSpd { get; set; }

    public int? PolizaDigital { get; set; }

    public double? EmpleadorCuit { get; set; }

    public int? FechaInicio { get; set; }

    public int? FechaFinal { get; set; }

    public string? PolizaEstado { get; set; }
}
