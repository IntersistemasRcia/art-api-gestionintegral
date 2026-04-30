namespace core.Contracts;

public interface IUsuarioService
{
    string? GetRolId();

    string? GetRolName();

    string? GetUserId();

    bool TieneAccesoEmpresas(List<int> requestEmpresasId, List<int> usuarioEmpresas);
}
