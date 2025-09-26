using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioPasivoGlobalArt
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public int? SsnpasGloInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public decimal? MontoReservaValJudicial { get; set; }

    public decimal? MontoReservaPasivoGlobal { get; set; }

    public decimal? CantJuiciosAbiertosBalance { get; set; }

    public decimal? CantJuiciosAbiertosConPagos { get; set; }

    public decimal? PagosJuiciosAbiertos { get; set; }
}
