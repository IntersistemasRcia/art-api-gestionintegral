using APIArt.core.Contracts;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Create;

public class SRTComercializadorCreateHandler : IRequestHandler<SRTComercializadorCreateCommand, SRTComercializadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorVm> Handle(SRTComercializadorCreateCommand request, CancellationToken cancellationToken)
    {
        var entity = mapper.Map<SRTComercializador>(request);

        await unitOfWork.Repository<SRTComercializador>().AddAsync(entity);

        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorVm>(entity);
    }
}
