using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccEstudioBiologico
{
    public int Interno { get; set; }

    public int? SustanciaInterno { get; set; }

    public int? IdEstudioBiologicoEspecifico { get; set; }

    public int? CantidadFrecuencia { get; set; }

    public int? IdUnidadFrecuencia { get; set; }

    public string? AnalisisEstudiosComplementacion { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public string? SrtsvcctfDescripcion { get; set; }
}
