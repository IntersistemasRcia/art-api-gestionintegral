using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioEstadoCoberInvExc
{
    public int Interno { get; set; }

    public int? SsnenvEstCobInterno { get; set; }

    public string? CodSsn { get; set; }

    public string? TipoExceso { get; set; }

    public int? SsnecieInterno { get; set; }

    public int? SsnestCobInterno { get; set; }

    public int? SsnespInterno { get; set; }

    public decimal? ValorContable { get; set; }

    public int? SsntipExcInterno { get; set; }
}
