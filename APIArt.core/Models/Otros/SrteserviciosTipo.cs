using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SrteserviciosTipo
{
    public int Interno { get; set; }

    public int Ttraid { get; set; }

    public int Ttraidcategoria { get; set; }

    public int Ttraidtipoactor { get; set; }

    public string Ttranombre { get; set; } = null!;

    public string Ttradescripcion { get; set; } = null!;
}
