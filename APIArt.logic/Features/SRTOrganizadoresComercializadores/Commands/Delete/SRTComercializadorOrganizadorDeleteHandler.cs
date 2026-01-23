using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Models.SRT;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Commands.Delete;

public class SRTComercializadorOrganizadorDeleteHandler : IRequestHandler<SRTComercializadorOrganizadorDeleteCommand, bool>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorOrganizadorDeleteHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<bool> Handle(SRTComercializadorOrganizadorDeleteCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializadorOrganizador>().GetFirstOrDefaultAsync(request.Id);
        if (record == null)
            throw new NotFoundException("No existe ComercializadorOrganizador");

        mapper.Map(request, record);

        unitOfWork.Repository<SRTComercializadorOrganizador>().DeleteAsync(record);
        await unitOfWork.CommitAsync();

        return true;
    }
}
