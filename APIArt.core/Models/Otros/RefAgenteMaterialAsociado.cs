using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefAgenteMaterialAsociado
{
    public int Interno { get; set; }

    public int? Codigo { get; set; }

    public string? AgenteMaterialAsociado { get; set; }
}
