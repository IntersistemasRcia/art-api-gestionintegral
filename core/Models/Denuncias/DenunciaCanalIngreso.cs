using core.Models.Common;

namespace core.Models.Denuncias;

public class DenunciaCanalIngreso : AuditableModel
{
    public string? Descripcion { get; set; }
}
