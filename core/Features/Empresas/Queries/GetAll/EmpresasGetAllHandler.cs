using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models;
using core.Vms;
using core.Features.Empresas.Specs;
using AutoMapper;
using Dapper;
using MediatR;

namespace core.Features.Empresas.Queries.GetAll;

public class EmpresasGetAllHandler(
          IUnitOfWork uow
        , IMapper mapper
    ) : IRequestHandler<EmpresasGetAllQuery, IReadOnlyList<EmpresaConEstadisticasVm>>
{
    public async Task<IReadOnlyList<EmpresaConEstadisticasVm>> Handle(EmpresasGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await uow.Repository<ReferenteDato>().GetAllAsync(new EmpresaSpec(request));
        //if (list == null || !list.Any())
        //    throw new NotFoundException("No se encontraron Empresas");

        List<EmpresaConEstadisticasVm> resultList = [];
        foreach (var item in list)
        {
            item.TrimAllStrings();
            EmpresaConEstadisticasVm result = new();
            mapper.Map<ReferenteDato, EmpresaVm>(item, result);
            result.CantidadUsuarios = await uow.Connection.SQL(SqlInformation.ARTAuth)
                .ExecuteScalarAsync<int>(
                    "SELECT COUNT(1)" +
                    " FROM Usuarios" +
                    " WHERE Id IN (SELECT UsuarioId FROM UsuariosEmpresas WHERE EmpresaId=@EmpresaId)"
                    , new { EmpresaId = result.Interno }
                );
            var parEntValor = await uow.Connection.SQL(SqlInformation.ARTAuth)
                .ExecuteScalarAsync<string>(
                    "SELECT PE.Valor" +
                    " FROM ParametrosEntidades PE" +
                    " JOIN Parametros P ON P.Id=PE.ParametroId" +
                    " WHERE PE.EntidadTipo=@EntidadTipo" +
                        " AND PE.EntidadId=@EntidadId" +
                        " AND P.Nombre=@ParametroNombre" +
                        " AND (P.DeletedDate IS NULL OR GETDATE()<P.DeletedDate)"
                    , new
                    {
                        ParametroNombre = "CantidadUsuariosEmpresa",
                        EntidadTipo = "Empresa",
                        EntidadId = result.Interno,
                    }
                );
            result.CantidadUsuariosMaxima = int.TryParse(parEntValor, out var intValue) ? intValue : 0;
            resultList.Add(result);
        }

        return resultList;
    }
}
