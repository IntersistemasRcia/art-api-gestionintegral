using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetById;

public class SRTComercializadorGOrganizadorGetByIdHandler : IRequestHandler<SRTComercializadorGOrganizadorGetByIdQuery, SRTComercializadorGOrganizadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorGOrganizadorGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorGOrganizadorVm> Handle(SRTComercializadorGOrganizadorGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(request.Id);
        if (record == null)
            throw new NotFoundException("No se encontró SRTComercializadorGOrganizador");

        return mapper.Map<SRTComercializadorGOrganizadorVm>(record);
    }
}
