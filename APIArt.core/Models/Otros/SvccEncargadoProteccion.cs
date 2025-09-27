using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccEncargadoProteccion
{
    public int Interno { get; set; }

    public int? EquipoRadiologicoInterno { get; set; }

    public int? IdEncargadoDeProteccionRadiologica { get; set; }

    public double? Cuil { get; set; }

    public string? TituloProfesional { get; set; }

    public string? MatriculaProfesional { get; set; }

    public string? NroHabilitacion { get; set; }

    public DateOnly? FechaInsert { get; set; }
}
