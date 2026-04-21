using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models;
using core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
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
        var record = await unitOfWork.Repository<SRTComercializador>().GetFirstOrDefaultAsync(request.Id);
        if (record == null)
            throw new NotFoundException("No se encontró SRTComercializador");

        record.TrimAllStrings();
        var data = mapper.Map<SRTComercializadorVm>(record);        

        var srtComercializador = (await unitOfWork.Repository<SRTComercializadorAsociado>().GetAllAsync(x => x.SRTComercializadorInterno == record.Interno)).RegistrosVigentesActivos();
        foreach (var comercializadorAsociado in srtComercializador)
        {
            if (comercializadorAsociado.AsociadoId > 0)
            {
                switch (comercializadorAsociado.Tipo)
                {
                    case "Organizador":

                        var comercializadorGOrganizador = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(comercializadorAsociado.AsociadoId);
                        if (comercializadorGOrganizador != null)
                        {
                            comercializadorGOrganizador.TrimAllStrings();
                            data.ComercializadorAsociados.Add(new SRTComercializadorAsociadoVm
                            {
                                AsociadoId = comercializadorAsociado.AsociadoId,
                                Tipo = comercializadorAsociado.Tipo,
                                Descripcion = comercializadorGOrganizador.Descripcion,
                                Interno = comercializadorGOrganizador.Interno
                            });
                        }

                        break;


                    case "Grupo":
                        var comercializadorGrupo = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(comercializadorAsociado.AsociadoId);
                        if (comercializadorGrupo != null)
                        {
                            comercializadorGrupo.TrimAllStrings();
                            data.ComercializadorAsociados.Add(new SRTComercializadorAsociadoVm
                            {
                                AsociadoId = comercializadorAsociado.AsociadoId,
                                Tipo = comercializadorAsociado.Tipo,
                                Descripcion = comercializadorGrupo.Descripcion,
                                Interno = comercializadorGrupo.Interno
                            });
                        }
                        break;
                }

            }
            else
            {
                data.ComercializadorAsociados.Add(new SRTComercializadorAsociadoVm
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
