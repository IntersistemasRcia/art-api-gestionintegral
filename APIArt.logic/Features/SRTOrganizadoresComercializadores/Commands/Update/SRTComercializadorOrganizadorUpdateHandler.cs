using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Update;

public class SRTComercializadorOrganizadorUpdateHandler : IRequestHandler<SRTComercializadorOrganizadorUpdateCommand, SRTComercializadorOrganizadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorOrganizadorUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorOrganizadorVm> Handle(SRTComercializadorOrganizadorUpdateCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializadorOrganizador>().GetFirstOrDefaultAsync(request.Interno);
        if (record == null)
            throw new NotFoundException("No existe ComercializadorOrganizador");
        mapper.Map(request, record);

        unitOfWork.Repository<SRTComercializadorOrganizador>().UpdateAsync(record);
        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorOrganizadorVm>(record);
    }
}
