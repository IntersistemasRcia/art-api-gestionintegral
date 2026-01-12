using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetAll;

public class SRTGruposOrganizadoresGetAllHandler : IRequestHandler<SRTGruposOrganizadoresGetAllQuery, List<SRTGrupoOrganizadorVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTGruposOrganizadoresGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<List<SRTGrupoOrganizadorVm>> Handle(SRTGruposOrganizadoresGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<SRTGrupoOrganizador>().GetAllAsync();
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron SRTGruposOrganizadores");

        return mapper.Map<List<SRTGrupoOrganizadorVm>>(list);
    }
}
