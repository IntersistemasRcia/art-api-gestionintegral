using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtsiniestralidadDiagnostico
{
    public int Interno { get; set; }

    public string Diagnostico { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
