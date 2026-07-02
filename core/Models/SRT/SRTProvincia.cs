using core.Models.Common;

namespace core.Models;

public class SRTProvincia : BaseModel
{
    public int ProvinciaDGI { get; set; }

    public string Nombre { get; set; } = null!;
}
