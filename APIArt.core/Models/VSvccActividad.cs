using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccActividad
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

    public int? SvccPueCiuo { get; set; }

    public string? SvccPueNombre { get; set; }

    public int? SvccSecCiiu { get; set; }

    public string? SvccSecNombre { get; set; }

    public string? SvccSusNombreComercial { get; set; }
}
