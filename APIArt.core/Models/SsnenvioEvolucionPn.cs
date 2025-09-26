using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioEvolucionPn
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? Codigo { get; set; }

    public int? SsnevoPnInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsncoEepnInterno { get; set; }

    public decimal? CapitalAccCirculacion { get; set; }

    public decimal? CapitalAccEmitir { get; set; }

    public decimal? AportesNoCapitalizado { get; set; }

    public decimal? AjustesNoCapitalizado { get; set; }

    public decimal? ReservaLegal { get; set; }

    public decimal? OtrasReservas { get; set; }

    public decimal? ReservaAcumulada { get; set; }

    public decimal? ReservaRevaluoInm { get; set; }
}
