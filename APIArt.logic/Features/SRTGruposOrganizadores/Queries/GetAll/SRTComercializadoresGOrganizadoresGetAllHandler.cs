using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetAll;

public class SRTComercializadoresGOrganizadoresGetAllHandler : IRequestHandler<SRTComercializadoresGOrganizadoresGetAllQuery, List<SRTComercializadorGOrganizadorVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadoresGOrganizadoresGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<List<SRTComercializadorGOrganizadorVm>> Handle(SRTComercializadoresGOrganizadoresGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetAllAsync(new SRTComercializadoresGOrganizadoresSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron SRTGruposOrganizadores");

        return mapper.Map<List<SRTComercializadorGOrganizadorVm>>(list);
    }
}
