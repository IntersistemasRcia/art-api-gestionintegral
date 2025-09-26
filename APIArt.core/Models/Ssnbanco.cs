using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Ssnbanco
{
    public int Interno { get; set; }

    public string? CodigoBic { get; set; }

    public string? Nombre { get; set; }

    public string? Pais { get; set; }
}
