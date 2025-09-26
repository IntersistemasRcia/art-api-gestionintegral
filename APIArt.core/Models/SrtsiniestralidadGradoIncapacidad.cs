using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtsiniestralidadGradoIncapacidad
{
    public int Interno { get; set; }

    public int Codigo { get; set; }

    public string Gradoincapacidad { get; set; } = null!;

    public string Brevedescrip { get; set; } = null!;
}
