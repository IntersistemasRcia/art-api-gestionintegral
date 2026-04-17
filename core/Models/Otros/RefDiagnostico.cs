using System;
using System.Collections.Generic;

namespace core.Models;

public partial class RefDiagnostico
{
    public string Cie10 { get; set; } = null!;

    public string? Diagnostico { get; set; }

    public bool? Inactivo { get; set; }
}
