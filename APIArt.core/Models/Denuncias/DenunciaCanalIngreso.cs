using APIArt.core.Models.Common;

namespace APIArt.core.Models.Denuncias;

public class DenunciaCanalIngreso : AuditableModel
{
    public string? Descripcion { get; set; }
}
