using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class DenunciaInstanciaImagene
{
    public int Interno { get; set; }

    public int? InternoDenInst { get; set; }

    public int? InternoRefDenImgTipo { get; set; }

    public string? ArchivoNombre { get; set; }

    public byte[]? Imagen { get; set; }
}
