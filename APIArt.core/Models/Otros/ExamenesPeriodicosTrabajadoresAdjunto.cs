using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class ExamenesPeriodicosTrabajadoresAdjunto
{
    public int Interno { get; set; }

    public int? ExamenesPeriodicosInterno { get; set; }

    public int? ExamenesPeriodicosTrabajadoresInterno { get; set; }

    public string? Adjunto { get; set; }
}
