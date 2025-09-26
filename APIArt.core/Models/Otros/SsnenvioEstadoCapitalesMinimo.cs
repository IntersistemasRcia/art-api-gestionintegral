using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioEstadoCapitalesMinimo
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? Codigo { get; set; }

    public int? SsnesCaMiInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsncmInterno { get; set; }

    public decimal? ValorContable { get; set; }
}
