using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioInversion
{
    public int Interno { get; set; }

    public DateTime? EnvioFechaHora { get; set; }

    public string? EnvioOperacion { get; set; }

    public int? SsninvInterno { get; set; }

    public string? TipoEntrega { get; set; }

    public int? Cronograma { get; set; }

    public short? CodigoCompania { get; set; }
}
