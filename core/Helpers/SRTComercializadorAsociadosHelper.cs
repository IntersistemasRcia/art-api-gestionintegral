using core.Models.SRT;

namespace core.Helpers;

public static class SRTComercializadorAsociadosHelper
{
    public static IReadOnlyList<SRTComercializadorAsociado> RegistrosVigentesActivos(this IReadOnlyList<SRTComercializadorAsociado> usuarioEmpresas)
    {
        return usuarioEmpresas.Where(x => x.FechaBaja == null && x.DeletedAt == null).ToList();
    }

    public static IReadOnlyList<SRTComercializadorAsociado> RegistrosActivos(this IReadOnlyList<SRTComercializadorAsociado> usuarioEmpresas)
    {
        return usuarioEmpresas.Where(x => x.DeletedAt == null).ToList();
    }
}
