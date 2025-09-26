using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Srtenvio
{
    public int Interno { get; set; }

    public byte? EsBaja { get; set; }

    public string? TipoArchivo { get; set; }

    public string? NombreArchivo { get; set; }

    public DateTime? FechaHora { get; set; }
}
