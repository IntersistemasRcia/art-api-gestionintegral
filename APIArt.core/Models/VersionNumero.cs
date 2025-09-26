using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class VersionNumero
{
    public int Interno { get; set; }

    public int? FechaInicio { get; set; }

    public int? FechaCierre { get; set; }

    public string? Caracteristicas { get; set; }
}
