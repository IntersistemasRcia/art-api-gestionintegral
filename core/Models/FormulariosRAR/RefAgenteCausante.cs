using core.Models.Common;

namespace core.Models.FormulariosRAR;

public partial class RefAgenteCausante : BaseModel
{
    public int? Codigo { get; set; }

    public string? AgenteCausante { get; set; }

    public string? AgenteTipo { get; set; }
}
