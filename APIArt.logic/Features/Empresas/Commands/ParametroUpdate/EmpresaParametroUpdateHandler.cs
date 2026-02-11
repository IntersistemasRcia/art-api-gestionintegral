using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Vms;
using Dapper;
using MediatR;
//using Microsoft.AspNetCore.Http;
//using System.Security.Claims;

namespace APIArt.logic.Features.Empresas.Commands.ParametroUpdate;

public class EmpresaParametroUpdateHandler(
        IUnitOfWork uow
        //, IHttpContextAccessor httpContextAccessor
    ) : IRequestHandler<EmpresaParametroUpdateCommand, ParametroVm>
{
    public async Task<ParametroVm> Handle(EmpresaParametroUpdateCommand request, CancellationToken cancellationToken)
    {
        ParametroVm par = new()
        {
            Nombre = request.Nombre,
            Valor = request.Valor,
        };

        var parEntId = await uow.Connection.SQL(SqlInformation.ARTAuth)
            .QueryFirstOrDefaultAsync<int?>(
                "SELECT" +
                    " ParEnt.Id" +
                " FROM Parametros Par" +
                " JOIN ParametrosEntidades ParEnt" +
                    " ON Par.Id=ParEnt.ParametroId" +
                " WHERE (Par.DeletedDate IS NULL OR GETDATE()<Par.DeletedDate)" +
                    " AND Par.Nombre=@Par_Nombre" +
                    " AND (ParEnt.DeletedDate IS NULL OR GETDATE()<ParEnt.DeletedDate)" +
                    " AND ParEnt.EntidadTipo=@ParEnt_EntidadTipo" +
                    " AND ParEnt.EntidadId=@ParEnt_EntidadId" +
                " ORDER BY ParEnt.Id DESC"
                , new {
                    ParEnt_EntidadTipo = "Empresa",
                    ParEnt_EntidadId = request.EmpresaId,
                    Par_Nombre = par.Nombre,
                }
            )
            ?? throw new NotFoundException("Parametro de empresa no encontrado");

        //var user = httpContextAccessor.HttpContext?.User;

        await uow.Connection.SQL(SqlInformation.ARTAuth)
            .ExecuteAsync(
                "UPDATE ParEnt SET" +
                    " ParEnt.Valor=@ParEnt_Valor" +
                    ",ParEnt.LastModifiedDate=GETDATE()" +
                    ",ParEnt.LastModifiedBy=@ParEnt_LastModifiedBy" +
                " FROM ParametrosEntidades ParEnt" +
                " WHERE ParEnt.Id=@ParEnt_Id"
                , new
                {
                    ParEnt_Id = parEntId,
                    ParEnt_Valor = par.Valor,
                    ParEnt_LastModifiedBy = string.Empty,//user?.FindFirstValue("userId"),
                }
            );

        return par;
    }
}
