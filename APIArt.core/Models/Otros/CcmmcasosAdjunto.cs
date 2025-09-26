using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class CcmmcasosAdjunto
{
    public int Interno { get; set; }

    public int CcmmcasosInterno { get; set; }

    public int? TipoInterno { get; set; }

    public string? Nombre { get; set; }

    public byte[]? Valor { get; set; }
}
