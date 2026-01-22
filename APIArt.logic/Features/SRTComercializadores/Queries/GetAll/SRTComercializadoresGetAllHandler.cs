using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetAll;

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
        var list = await unitOfWork.Repository<VComercializador>().GetAllAsync(new SRTComercializadoresSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron SRTComercializadores");

        return mapper.Map<List<SRTComercializadorVm>>(list);
        //foreach (var item in data.Where(x => x.ReferenteDatosInterno > 0))
        //{
        //    item.ReferenteDatosRazonSocial = (await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.Interno == item.ReferenteDatosInterno))?.RazonSocial ?? string.Empty;
        //}

        //return data;
    }
}
