using System;
using System.Collections.Generic;

namespace core.Models;

public partial class AfipArchivo
{
    public int Interno { get; set; }

    public string? NombreArchivo { get; set; }

    public int? ProcesoFecha { get; set; }

    public int? ProcesoHora { get; set; }

    public string? TipoArchivo { get; set; }
}
