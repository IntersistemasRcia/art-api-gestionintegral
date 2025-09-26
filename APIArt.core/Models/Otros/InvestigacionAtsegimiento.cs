using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class InvestigacionAtsegimiento
{
    public int Interno { get; set; }

    public int? InvestigacionAtinterno { get; set; }

    public int? InvestigacionAtmedidasInterno { get; set; }

    public DateOnly? PrimeraVerificacion { get; set; }

    public DateOnly? Cumplimiento { get; set; }

    public DateOnly? Incumplimiento { get; set; }
}
