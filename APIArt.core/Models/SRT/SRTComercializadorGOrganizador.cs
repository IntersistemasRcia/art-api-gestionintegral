using APIArt.core.Models;
using APIArt.core.Models.Common;

namespace ArtApiGestionIntegral.core.Models.SRT;

public class SRTComercializadorGOrganizador : AuditableModel
{
    public string? Descripcion { get; set; }

    public long CUIL { get; set; }

    public string? Email { get; set; }

    public string? Telefono { get; set; }

    public int ReferenteDatosInterno { get; set; }
}
