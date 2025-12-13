using APIArt.core.Models.Common;

namespace APIArt.core.Models;

public partial class RefPais : BaseModel
{
    public string? Denominacion { get; set; }

    public string? Pais { get; set; }
}
