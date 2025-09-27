using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SvccSector
{
    public int Interno { get; set; }

    public int? EstablecimientoDeclaradoInterno { get; set; }

    public int? IdSector { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public string? Nombre { get; set; }

    public int? Ciiu { get; set; }
}
