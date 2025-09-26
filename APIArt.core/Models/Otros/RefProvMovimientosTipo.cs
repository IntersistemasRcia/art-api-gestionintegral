using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefProvMovimientosTipo
{
    public int Interno { get; set; }

    public string? Descripcion { get; set; }

    public byte? EsDebe { get; set; }

    public byte? EsRetencion { get; set; }

    public string? Observaciones { get; set; }
}
