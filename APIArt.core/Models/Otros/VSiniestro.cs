using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSiniestro
{
    public int Interno { get; set; }

    public int? DenunciaNro { get; set; }

    public double? SiniestroNro { get; set; }

    public string? SiniestroTipo { get; set; }

    public double? EmpCuit { get; set; }

    public double? EmpPoliza { get; set; }

    public string? EmpRazonSocial { get; set; }

    public double? AfiCuil { get; set; }

    public string? AfiNombre { get; set; }

    public double? PrestadorCuit { get; set; }

    public string? PrestadorRazonSocial { get; set; }

    public string? TipoAccidente { get; set; }

    public int? SiniestroFecha { get; set; }

    public int? SiniestroHora { get; set; }

    public int? TomaConocimientoFecha { get; set; }
}
