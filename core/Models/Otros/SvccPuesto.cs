using System;
using System.Collections.Generic;

namespace core.Models;

public partial class SvccPuesto
{
    public int Interno { get; set; }

    public int? EstablecimientoDeclaradoInterno { get; set; }

    public int? IdPuesto { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public string? Nombre { get; set; }

    public int? Ciuo { get; set; }
}
