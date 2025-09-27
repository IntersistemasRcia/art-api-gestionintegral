using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Conciliadore
{
    public int Interno { get; set; }

    public int? Codigo { get; set; }

    public string? Nombre { get; set; }

    public string? Apellido { get; set; }

    public string? Domicilio { get; set; }
}
