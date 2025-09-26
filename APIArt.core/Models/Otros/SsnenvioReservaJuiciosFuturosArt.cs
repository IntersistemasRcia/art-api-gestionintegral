using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioReservaJuiciosFuturosArt
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public int? SsnreJuFuInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public DateOnly? FechaEmision { get; set; }

    public decimal? CapitasCierre { get; set; }

    public decimal? PorcentajeUtil { get; set; }

    public decimal? MontoReservaPorContrato { get; set; }
}
