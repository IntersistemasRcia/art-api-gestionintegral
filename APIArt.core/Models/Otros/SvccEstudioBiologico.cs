using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccEstudioBiologico
{
    public int Interno { get; set; }

    public int? SustanciaInterno { get; set; }

    public int? IdEstudioBiologicoEspecifico { get; set; }

    public int? CantidadFrecuencia { get; set; }

    public int? IdUnidadFrecuencia { get; set; }

    public string? AnalisisEstudiosComplementacion { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
