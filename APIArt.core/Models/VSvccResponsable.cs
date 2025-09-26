using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VSvccResponsable
{
    public int Interno { get; set; }

    public int? EstablecimientoDeclaradoInterno { get; set; }

    public int? IdResponsable { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public double? CuilCuit { get; set; }

    public int? IdContratacion { get; set; }

    public int? IdRepresentacion { get; set; }

    public int? IdTipoProfesionalResponsable { get; set; }

    public string? Matricula { get; set; }

    public int? CantHorasAsignadas { get; set; }

    public string? SrtsvcctcDescripcion { get; set; }

    public string? SrtsvcctrDescripcion { get; set; }

    public string? SrtsvccttprDescripcion { get; set; }
}
