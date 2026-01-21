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
        var list = await unitOfWork.Repository<VPoliza>().GetAllAsync(new SRTPolizasSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron SRTPolizas");
            
            return mapper.Map<List<SRTPolizaVm>>(list);        
    }
}
