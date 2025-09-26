using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Srtlocalidade
{
    public int Interno { get; set; }

    public string Nombre { get; set; } = null!;

    public int Provinciadgi { get; set; }

    public int Provinciaid { get; set; }

    public string Codigo { get; set; } = null!;

    public int Fechabaja { get; set; }
}
