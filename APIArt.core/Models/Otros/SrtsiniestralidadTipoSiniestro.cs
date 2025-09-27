using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtsiniestralidadTipoSiniestro
{
    public int Interno { get; set; }

    public string Tipo { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
