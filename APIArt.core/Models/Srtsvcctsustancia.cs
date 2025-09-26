using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Srtsvcctsustancia
{
    public int Interno { get; set; }

    public int Codigo { get; set; }

    public string Descripcion { get; set; } = null!;

    public int Codigoesop { get; set; }
}
