using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Delete;

public class SRTComercializadorDeleteHandler : IRequestHandler<SRTComercializadorDeleteCommand, SRTComercializadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorDeleteHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorVm> Handle(SRTComercializadorDeleteCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializador>().GetFirstOrDefaultAsync(request.Id);
        if (record == null)
            throw new NotFoundException("No existe Comercializador");

        unitOfWork.Repository<SRTComercializador>().DeleteAsync(record);
        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorVm>(record);
    }
}
