using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public class SRTProvincia : BaseModel
{
    public int ProvinciaDGI { get; set; }

    public string Nombre { get; set; } = null!;
}
