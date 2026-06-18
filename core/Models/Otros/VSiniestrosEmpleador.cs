using System;
using System.Collections.Generic;
using core.Models.Common;

namespace core.Models;

public partial class VSiniestrosEmpleador : BaseModel
{
    public int? DenunciaNro { get; set; }

    public double? SiniestroNro { get; set; }

    public double? EmpCuit { get; set; }

    public double? TrabCuil { get; set; }

    public string? TrabNombre { get; set; }

    public string? Establecimiento { get; set; }

    public string? TipoSiniestro { get; set; }

    public DateTime? SiniestroFechaHora { get; set; }

    public string? Diagnostico { get; set; }

    public string? SiniestroCategoria { get; set; }

    public DateTime? ProximoControlMedicoFechaHora { get; set; }

    public string? Prestador { get; set; }

    public DateOnly? AltaMedicaFecha { get; set; }
}
