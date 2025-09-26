using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnpasivoReclamacionesJudicialesArt
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public decimal? CantTotalCasos { get; set; }

    public decimal? MontoReservaBruta { get; set; }

    public decimal? ReservaNeta { get; set; }
}
