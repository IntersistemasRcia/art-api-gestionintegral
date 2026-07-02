using core.Models.Common;

namespace core.Models;

public partial class RefAgenteMaterialAsociado : BaseModel
{
    public int? Codigo { get; set; }

    public string? AgenteMaterialAsociado { get; set; }
}
