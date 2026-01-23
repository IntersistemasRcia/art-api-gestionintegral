using APIArt.core.Contracts;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Create;

public class SRTComercializadorGOrganizadorCreateHandler : IRequestHandler<SRTComercializadorGOrganizadorCreateCommand, SRTComercializadorGOrganizadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorGOrganizadorCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorGOrganizadorVm> Handle(SRTComercializadorGOrganizadorCreateCommand request, CancellationToken cancellationToken)
    {
        var entity = mapper.Map<SRTComercializadorGOrganizador>(request);

        await unitOfWork.Repository<SRTComercializadorGOrganizador>().AddAsync(entity);

        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorGOrganizadorVm>(entity);
    }
}
