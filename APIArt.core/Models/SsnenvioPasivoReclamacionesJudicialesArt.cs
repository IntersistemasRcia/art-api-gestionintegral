using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioPasivoReclamacionesJudicialesArt
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public int? SsnpaReJuInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public decimal? CantTotalCasos { get; set; }

    public decimal? MontoReservaBruta { get; set; }

    public decimal? ReservaNeta { get; set; }
}
