using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnreservaJuiciosFuturosArt
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public DateOnly? FechaEmision { get; set; }

    public decimal? CapitasCierre { get; set; }

    public decimal? PorcentajeUtil { get; set; }

    public decimal? MontoReservaPorContrato { get; set; }
}
