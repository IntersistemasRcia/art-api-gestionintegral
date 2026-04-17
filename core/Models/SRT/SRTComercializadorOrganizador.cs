using core.Models;
using core.Models.Common;

namespace core.Models.SRT;

public class SRTComercializadorOrganizador : AuditableModel
{
    public int SRTComercializadorGOrganizadorInterno { get; set; }

    public SRTComercializadorGOrganizador? SRTComercializadorGOrganizador { get; set; }

    public string? Observaciones { get; set; }

    public long CUIL { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public int ReferenteDatosInterno { get; set; }
}
