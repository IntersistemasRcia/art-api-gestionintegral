using System;
using System.Collections.Generic;
using core.Models.Common;

namespace core.Models;

public partial class SvccSector : BaseModel
{
    public int? EstablecimientoDeclaradoInterno { get; set; }

    public int? IdSector { get; set; }

    public DateOnly? FechaInsert { get; set; }

    public string? Nombre { get; set; }

    public int? Ciiu { get; set; }
}
