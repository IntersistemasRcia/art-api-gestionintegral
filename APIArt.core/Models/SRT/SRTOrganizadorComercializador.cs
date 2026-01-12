using APIArt.core.Models.Common;

namespace ArtApiGestionIntegral.core.Models.SRT;

public class SRTOrganizadorComercializador : AuditableModel
{
    public int SRTGrupoOrganizadorInterno { get; set; }

    public SRTGrupoOrganizador? SRTGrupoOrganizador { get; set; }

    public string? Observaciones { get; set; }
}
