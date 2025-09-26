using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefPreventorCapitadora
{
    public int InternoPc { get; set; }

    public int? Capitadora { get; set; }

    public int? Preventor { get; set; }

    public int? FechaAnulacion { get; set; }
}
