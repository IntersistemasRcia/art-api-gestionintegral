using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using ArtApiGestionIntegral.core.Models.SRT;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Delete;

public class SRTComercializadorGOrganizadorDeleteHandler : IRequestHandler<SRTComercializadorGOrganizadorDeleteCommand, bool>
{
    private readonly IUnitOfWork unitOfWork;

    public SRTComercializadorGOrganizadorDeleteHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(SRTComercializadorGOrganizadorDeleteCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(request.Id);
        if (record == null)
            throw new NotFoundException("No existe ComercializadorGrganizador");

        unitOfWork.Repository<SRTComercializadorGOrganizador>().Delete(record);
        await unitOfWork.CommitAsync();

        return true;
    }
}
