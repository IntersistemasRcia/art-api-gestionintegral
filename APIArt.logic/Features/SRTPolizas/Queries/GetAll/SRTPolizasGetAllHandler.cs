using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTPolizas.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTPolizas.Queries.GetAll;

public class SRTPolizasGetAllHandler : IRequestHandler<SRTPolizasGetAllQuery, IReadOnlyList<SRTPolizaVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTPolizasGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<SRTPolizaVm>> Handle(SRTPolizasGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<SRTPoliza>().GetAllAsync(new SRTPolizasSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron SRTPolizas");
            
            return mapper.Map<List<SRTPolizaVm>>(list);
        //foreach (var item in data.Where(x => x.SrtcomercializadorInterno > 0))
        //{
        //    item.SRTComercializadorDenominacion = (await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.Interno == item.SrtcomercializadorInterno))?.RazonSocial ?? string.Empty;

        //    var comercializador = await unitOfWork.Repository<SRTComercializador>().GetFirstOrDefaultAsync(x => x.Interno == item.SrtcomercializadorInterno);
        //    if (comercializador != null)
        //    {
        //        var organizadorComercializador = await unitOfWork.Repository<SRTOrganizadorComercializador>().GetFirstOrDefaultAsync(x => x.Interno == comercializador.SRTOrganizadorComercializadorInterno);
        //        if (organizadorComercializador != null)
        //        {
        //            item.SRTOrganizadorComercializadorInterno = organizadorComercializador.Interno;
        //            item.SRTOrganizadorComercializadorDescripcion = organizadorComercializador.Observaciones;

        //            var grupoOrganizador = await unitOfWork.Repository<SRTGrupoOrganizador>().GetFirstOrDefaultAsync(x => x.Interno == organizadorComercializador.SRTGrupoOrganizadorInterno);
        //            if (grupoOrganizador != null)
        //            {
        //                item.SRTGrupoOrganizadorInterno = grupoOrganizador.Interno;
        //                item.SRTGrupoOrganizadorDescripcion = grupoOrganizador.Descripcion;
        //            }                    
        //        }
        //    }
        //}

        //return data;
    }
}
