using core.Contracts;
using core.Exceptions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace infrastructure.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IHttpContextAccessor _contextAccesor;

    public UsuarioService(IHttpContextAccessor contextAccesor)
    {
        _contextAccesor = contextAccesor;
    }

    public string? GetRolId()
    {
        return _contextAccesor.HttpContext?.User.FindFirst("RolId")?.Value;
    }

    public string? GetRolName()
    {
        return _contextAccesor.HttpContext?.User.FindFirst(ClaimTypes.Role)?.Value;
    }

    public string? GetUserId()
    {
        return _contextAccesor.HttpContext?.User.FindFirst("userId")?.Value;
    }

    public bool TieneAccesoEmpresas(List<int> requestEmpresasId, List<int> usuarioEmpresas)
    {
        if (requestEmpresasId == null || !requestEmpresasId.Any())
        {
            throw new BadRequestException("No se han especificado empresas para verificar el acceso.");
        }

        if (usuarioEmpresas == null || !usuarioEmpresas.Any())
        {
            throw new ForbiddenException("El usuario no tiene acceso a ninguna empresa.");
        }

        if (!requestEmpresasId.Any(e => usuarioEmpresas.Contains(e)))
        {
            throw new ForbiddenException("No tiene acceso a las empresas solicitadas.");
        }

        return true;
    }
}
