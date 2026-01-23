using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRAR.Queries.GetById;
using APIArt.logic.Features.FormulariosRAR.Specs;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Update;

public class SRTComercializadorUpdateHandler : IRequestHandler<SRTComercializadorUpdateCommand, SRTComercializadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorVm> Handle(SRTComercializadorUpdateCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializador>().GetFirstOrDefaultAsync(request.Interno);
        if (record == null)
            throw new NotFoundException("No existe Comercializador");

        mapper.Map(request, record);

        unitOfWork.Repository<SRTComercializador>().UpdateAsync(record);
        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorVm>(record);
    }
}
