using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.Denuncias.Specs;
using core.Helpers;
using core.Models.Denuncias;
using Dapper;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace core.Features.Denuncias.Queries.GetDenunciasEvoluciones;

public class DenunciaEvolucionesHandler : IRequestHandler<DenunciaEvolucionesQuery, IReadOnlyList<DenunciaInstanciaVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;
    private readonly IHttpContextAccessor _contextAccesor;

    public DenunciaEvolucionesHandler(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor contextAccesor)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
        _contextAccesor = contextAccesor;
    }

    public async Task<IReadOnlyList<DenunciaInstanciaVm>> Handle(DenunciaEvolucionesQuery request, CancellationToken cancellationToken)
    {
        var denuncia = await unitOfWork.Repository<Denuncia>().GetFirstOrDefaultAsync(x => x.DenunciaNro == request.DenunciaNro);
        if (denuncia == null)
        {
            throw new NotFoundException("No se encontró la denuncia");
        }

        //Obtengo el rol y todos los usuarios con ese mismo Rol
        if (request.VerTodas == false)
        {
            var roleId = _contextAccesor.HttpContext.User.Claims.FirstOrDefault(x => x.Type == "RoleId")?.Value;
            request.CreatedBy = (await unitOfWork.SqlConnection.QueryAsync<string>("SELECT UserId FROM [ARTAuth].[dbo].[UsuariosRoles] WHERE RoleId = @RoleId", new { RoleId = roleId })).ToList();
        }        

        var records = await unitOfWork.Repository<DenunciaInstancia>().GetAllAsync(new DenunciaInstanciasSpec(request));

        foreach (var record in records)
        {
            record.TrimAllStrings();
        }

        try
        {
            var data = mapper.Map<IReadOnlyList<DenunciaInstanciaVm>>(records);
            return data;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al mapear DenunciaInstancia: {ex.Message}");
            throw;
        }
    }
}
