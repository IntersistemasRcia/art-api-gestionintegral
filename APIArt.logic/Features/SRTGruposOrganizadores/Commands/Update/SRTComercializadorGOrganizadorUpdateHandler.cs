using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Update;

public class SRTComercializadorGOrganizadorUpdateHandler : IRequestHandler<SRTComercializadorGOrganizadorUpdateCommand, SRTComercializadorGOrganizadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorGOrganizadorUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorGOrganizadorVm> Handle(SRTComercializadorGOrganizadorUpdateCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(request.Interno);
        if (record == null)
            throw new NotFoundException("No existe ComercializadorGrganizador");

        mapper.Map(request, record);

        unitOfWork.Repository<SRTComercializadorGOrganizador>().UpdateAsync(record);
        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorGOrganizadorVm>(record);
    }
}
