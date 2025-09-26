using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtsiniestralidadEgreso
{
    public int Interno { get; set; }

    public string Egreso { get; set; } = null!;

    public string Descripcion { get; set; } = null!;
}
