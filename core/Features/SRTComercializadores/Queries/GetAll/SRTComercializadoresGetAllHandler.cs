using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.SRTComercializadores.Specs;
using core.Helpers;
using core.Models;
using core.Models.SRT;
using Dapper;
using MediatR;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace core.Features.SRTComercializadores.Queries.GetAll;

public class SRTComercializadoresGetAllHandler : IRequestHandler<SRTComercializadoresGetAllQuery, IReadOnlyList<SRTComercializadorVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadoresGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<SRTComercializadorVm>> Handle(SRTComercializadoresGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<SRTComercializador>().GetAllAsync(new SRTComercializadoresSpec(request));
        var data = mapper.Map<IReadOnlyList<SRTComercializadorVm>>(list);

        foreach (var item in data)
        {
            item.TrimAllStrings();

            foreach (var comercializadorAsociado in item.ComercializadorAsociados.RegistrosVigentesActivos())
            {
                if (comercializadorAsociado.AsociadoId > 0)
                {
                    switch (comercializadorAsociado.Tipo)
                    {
                        case "Organizador":

                            var comercializadorOrganizador = await unitOfWork.Repository<SRTComercializadorOrganizador>().GetFirstOrDefaultAsync(comercializadorAsociado.AsociadoId);
                            if (comercializadorOrganizador != null)
                            {
                                var referenteDatos = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == comercializadorOrganizador.CUIL);

                                comercializadorOrganizador.TrimAllStrings();
                                comercializadorAsociado.Descripcion = comercializadorOrganizador.Observaciones;
                                comercializadorAsociado.Interno = comercializadorOrganizador.Interno;
                                comercializadorAsociado.CUIL = comercializadorOrganizador?.CUIL ?? 0;
                                comercializadorAsociado.RazonSocial = referenteDatos?.RazonSocial ?? string.Empty;
                                comercializadorAsociado.SRTComercializadoresInternos = (await unitOfWork.SqlConnection.QueryAsync<SRTComercializadorAsociado>("SELECT * FROM SRTComercializadorAsociados WHERE AsociadoId = @AsociadoId AND Tipo = @Tipo",
                                    new { comercializadorAsociado.AsociadoId, comercializadorAsociado.Tipo })).ToList().RegistrosVigentesActivos().Select(X => X.SRTComercializadorInterno).ToList();
                            }

                            break;


                        case "Grupo":
                            var comercializadorGrupo = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(comercializadorAsociado.AsociadoId);
                            if (comercializadorGrupo != null)
                            {
                                var referenteDatos = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == comercializadorGrupo.CUIL);                                

                                comercializadorGrupo.TrimAllStrings();
                                comercializadorAsociado.Descripcion = comercializadorGrupo.Descripcion;
                                comercializadorAsociado.Interno = comercializadorGrupo.Interno;
                                comercializadorAsociado.CUIL = comercializadorGrupo?.CUIL ?? 0;
                                comercializadorAsociado.RazonSocial = referenteDatos?.RazonSocial ?? string.Empty;
                                comercializadorAsociado.SRTComercializadoresInternos = (await unitOfWork.SqlConnection.QueryAsync<SRTComercializadorAsociado>("SELECT * FROM SRTComercializadorAsociados WHERE AsociadoId = @AsociadoId AND Tipo = @Tipo", 
                                    new { comercializadorAsociado.AsociadoId, comercializadorAsociado.Tipo })).ToList().RegistrosVigentesActivos().Select(X => X.SRTComercializadorInterno).ToList();
                            }
                            break;
                    }

                }
                else
                {

                }
            }

            if (item.ComercializadorAsociados.Count == 0)
            {
                item.ComercializadorAsociados.Add(new SRTComercializadorAsociadoVm
                {
                    AsociadoId = 0,
                    Tipo = "Independiente",
                    Descripcion = string.Empty,
                    Interno = 0
                });
            }
        }

        return data;
    }
}
