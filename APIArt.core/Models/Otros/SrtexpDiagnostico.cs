using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtexpDiagnostico
{
    public int Interno { get; set; }

    public int Codigo { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
