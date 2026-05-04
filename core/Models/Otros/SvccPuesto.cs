using System;
using System.Collections.Generic;
using core.Models.Common;

namespace core.Models;

public partial class SvccPuesto : BaseModel
{
    public int? EstablecimientoDeclaradoInterno { get; set; }

    public int? IdPuesto { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public string? Nombre { get; set; }

    public int? Ciuo { get; set; }
}
