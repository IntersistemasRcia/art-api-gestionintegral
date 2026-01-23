using APIArt.core.Contracts;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Create;

public class SRTComercializadorOrganizadorCreateHandler : IRequestHandler<SRTComercializadorOrganizadorCreateCommand, SRTComercializadorOrganizadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorOrganizadorCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorOrganizadorVm> Handle(SRTComercializadorOrganizadorCreateCommand request, CancellationToken cancellationToken)
    {
        var entity = mapper.Map<SRTComercializadorOrganizador>(request);

        await unitOfWork.Repository<SRTComercializadorOrganizador>().AddAsync(entity);

        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorOrganizadorVm>(entity);
    }
}
