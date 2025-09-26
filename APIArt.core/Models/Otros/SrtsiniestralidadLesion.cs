using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtsiniestralidadLesion
{
    public int Interno { get; set; }

    public int Lesion { get; set; }

    public string Descripcion { get; set; } = null!;
}
