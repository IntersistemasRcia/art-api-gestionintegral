using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public partial class RefAgenteMaterialAsociado : BaseModel
{
    public int? Codigo { get; set; }

    public string? AgenteMaterialAsociado { get; set; }
}
