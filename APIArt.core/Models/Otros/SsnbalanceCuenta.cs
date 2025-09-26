using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class SsnbalanceCuenta
{
    public int Interno { get; set; }

    public int? SsnpreConInterno { get; set; }

    public int? SsnplaCueInterno { get; set; }

    public int? SsnsubRamInterno { get; set; }

    public decimal? ValorContable { get; set; }
}
