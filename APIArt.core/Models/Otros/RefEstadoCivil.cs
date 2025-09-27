using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefEstadoCivil
{
    public string Codigo { get; set; } = null!;

    public string? EstadoCivil { get; set; }
}
