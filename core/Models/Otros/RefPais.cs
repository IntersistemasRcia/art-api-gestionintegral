using core.Models.Common;

namespace core.Models;

public partial class RefPais : BaseModel
{
    public string? Denominacion { get; set; }

    public string? Pais { get; set; }
}
