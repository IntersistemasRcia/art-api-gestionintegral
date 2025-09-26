using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Juzgado
{
    public int Interno { get; set; }

    public int? Codigo { get; set; }

    public string? Descripcion { get; set; }

    public string? Fuero { get; set; }

    public string? Circunscripcion { get; set; }

    public int? NroSecretaria { get; set; }
}
