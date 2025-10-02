using APIArt.core.Models.Common;

namespace APIArt.core.Models.FormulariosRAR;

public partial class RefAgenteCausante : BaseModel
{
    public int? Codigo { get; set; }

    public string? AgenteCausante { get; set; }

    public string? AgenteTipo { get; set; }
}
