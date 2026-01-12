using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Queries.GetAll;

public class SRTOrganizadoresComercializadoresHandler : IRequestHandler<SRTOrganizadoresComercializadoresGetAllQuery, List<SRTOrganizadorComercializadorVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTOrganizadoresComercializadoresHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<List<SRTOrganizadorComercializadorVm>> Handle(SRTOrganizadoresComercializadoresGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<SRTOrganizadorComercializador>().GetAllAsync(new SRTOrganizadoresComercializadoresSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron SRTOrganizadoresComercializadores");     

        return mapper.Map<List<SRTOrganizadorComercializadorVm>>(list);
    }
}
