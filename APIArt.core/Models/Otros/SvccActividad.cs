using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccActividad
{
    public int Interno { get; set; }

    public int? TrabajadorInterno { get; set; }

    public int? PuestoInterno { get; set; }

    public int? SectorInterno { get; set; }

    public int? SustanciaInterno { get; set; }

    public int? IdActividad { get; set; }

    public int? IdPuestoDeclarado { get; set; }

    public int? IdSectorDeclarado { get; set; }

    public bool? Permanente { get; set; }

    public int? IdSustanciaDeclarada { get; set; }

    public DateOnly? FechaInicioExposicion { get; set; }

    public DateOnly? FechaFinExposicion { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
