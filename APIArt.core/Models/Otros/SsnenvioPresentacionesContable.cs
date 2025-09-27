using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioPresentacionesContable
{
    public int Interno { get; set; }

    public DateTime? EnvioFechaHora { get; set; }

    public string? EnvioOperacion { get; set; }

    public int? SsnpreConInterno { get; set; }

    public string? CodigoCompania { get; set; }

    public string? TipoEntrega { get; set; }

    public int? Cronograma { get; set; }
}
