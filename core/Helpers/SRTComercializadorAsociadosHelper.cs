using ArtApiGestionIntegral.core.Vms;
using core.Models.SRT;

namespace core.Helpers;

public static class SRTComercializadorAsociadosHelper
{
    public static List<SRTComercializadorAsociado> RegistrosVigentesActivos(this IReadOnlyList<SRTComercializadorAsociado> usuarioEmpresas)
    {
        return usuarioEmpresas.Where(x => x.FechaBaja == null && x.DeletedAt == null).ToList();
    }

    public static List<SRTComercializadorAsociadoVm> RegistrosVigentesActivos(this IReadOnlyList<SRTComercializadorAsociadoVm> usuarioEmpresas)
    {
        return usuarioEmpresas.Where(x => x.FechaBaja == null && x.DeletedAt == null).ToList();
    }

    public static List<SRTComercializadorAsociado> RegistrosActivos(this IReadOnlyList<SRTComercializadorAsociado> usuarioEmpresas)
    {
        return usuarioEmpresas.Where(x => x.DeletedAt == null).ToList();
    }
}
