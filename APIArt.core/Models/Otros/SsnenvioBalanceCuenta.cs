using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnenvioBalanceCuenta
{
    public int Interno { get; set; }

    public int? SsnenvPreConInterno { get; set; }

    public string? Cuenta { get; set; }

    public string? SubRamo { get; set; }

    public int? SsnbalCueInterno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsnplaCueInterno { get; set; }

    public int? SsnsubRamInterno { get; set; }

    public decimal? ValorContable { get; set; }
}
