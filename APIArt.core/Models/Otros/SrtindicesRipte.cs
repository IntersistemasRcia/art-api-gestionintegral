using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrtindicesRipte
{
    public int Interno { get; set; }

    public int Codigo { get; set; }

    public int InicioVigencia { get; set; }

    public decimal Valor { get; set; }

    public DateTime? FechaCarga { get; set; }
}
