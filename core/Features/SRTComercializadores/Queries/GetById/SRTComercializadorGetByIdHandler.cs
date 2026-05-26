using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.SRTComercializadores.Specs;
using core.Helpers;
using core.Models;
using core.Models.SRT;
using MediatR;

namespace core.Features.SRTComercializadores.Queries.GetById;

public class SRTComercializadorGetByIdHandler : IRequestHandler<SRTComercializadorGetByIdQuery, SRTComercializadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorVm> Handle(SRTComercializadorGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializador>().GetFirstOrDefaultAsync(new SRTComercializadoresSpec(request));
        if (record == null)
            throw new NotFoundException("No se encontró SRTComercializador");

        record.TrimAllStrings();
        record.ComercializadorAsociados = record.ComercializadorAsociados.RegistrosVigentesActivos();
        var data = mapper.Map<SRTComercializadorVm>(record);        

        foreach (var comercializadorAsociado in data.ComercializadorAsociados)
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
                        }
                        break;
                }

            }
            else
            {                
            }            
        }

        if (data.ComercializadorAsociados.Count == 0)
        {
            data.ComercializadorAsociados.Add(new SRTComercializadorAsociadoVm
            {
                AsociadoId = 0,
                Tipo = "Independiente",
                Descripcion = string.Empty,
                Interno = 0
            });
        }

        return data;
    }
}
