using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccEstudioAmbiental
{
    public int Interno { get; set; }

    public int? SustanciaInterno { get; set; }

    public int? IdEstudioAmbientalEspecifico { get; set; }

    public int? CantidadFrecuencia { get; set; }

    public int? IdUnidadFrecuencia { get; set; }

    public string? MetodologiaEmpleada { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public string? SrtsvcctfDescripcion { get; set; }
}
