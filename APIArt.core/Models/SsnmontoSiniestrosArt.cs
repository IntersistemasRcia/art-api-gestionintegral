using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnmontoSiniestrosArt
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public decimal? CantJuicios12m { get; set; }

    public decimal? StockJuiciosPrevio { get; set; }

    public decimal? PagosJuicios12m { get; set; }

    public decimal? RatioJuicioCierreStock { get; set; }
}
