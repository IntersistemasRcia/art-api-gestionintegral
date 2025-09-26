using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class Srtcesione
{
    public int Interno { get; set; }

    public int Cartcesora { get; set; }

    public int Cartreceptora { get; set; }

    public int Fpresentacion { get; set; }

    public int Fcorterecaudacion { get; set; }

    public bool Retroactiva { get; set; }

    public int Fcesion { get; set; }

    public int Nresolucion { get; set; }

    public int Fresolucion { get; set; }

    public bool Derogacion { get; set; }

    public string Tipooperacion { get; set; } = null!;
}
