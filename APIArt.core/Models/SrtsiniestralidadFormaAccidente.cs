using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtsiniestralidadFormaAccidente
{
    public int Interno { get; set; }

    public int FormaAccidente { get; set; }

    public string DescripcionFormaAccidente { get; set; } = null!;
}
