using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class InvestigacionAtcausa
{
    public int Interno { get; set; }

    public int? InvestigacionAtinterno { get; set; }

    public string? Descripcion { get; set; }
}
