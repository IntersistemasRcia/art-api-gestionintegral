using core.Contracts;
using core.Exceptions;
using core.Models.SRT;
using AutoMapper;
using MediatR;

namespace core.Features.SRTOrganizadoresComercializadores.Commands.Delete;

public class SRTComercializadorOrganizadorDeleteHandler : IRequestHandler<SRTComercializadorOrganizadorDeleteCommand, bool>
{
    private readonly IUnitOfWork unitOfWork;

    public SRTComercializadorOrganizadorDeleteHandler(IUnitOfWork unitOfWork)
    {
        this.unitOfWork = unitOfWork;
    }

    public async Task<bool> Handle(SRTComercializadorOrganizadorDeleteCommand request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializadorOrganizador>().GetFirstOrDefaultAsync(request.Id);
        if (record == null)
            throw new NotFoundException("No existe ComercializadorOrganizador");

        unitOfWork.Repository<SRTComercializadorOrganizador>().Delete(record);
        await unitOfWork.CommitAsync();

        return true;
    }
}
