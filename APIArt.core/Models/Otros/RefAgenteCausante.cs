using System;
using System.Collections.Generic;

namespace APIArt.core.Models;

public partial class RefAgenteCausante
{
    public int Interno { get; set; }

    public int? Codigo { get; set; }

    public string? AgenteCausante { get; set; }

    public string? AgenteTipo { get; set; }
}
