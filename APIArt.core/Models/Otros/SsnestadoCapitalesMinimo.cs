using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnestadoCapitalesMinimo
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsncmInterno { get; set; }

    public decimal? ValorContable { get; set; }
}
