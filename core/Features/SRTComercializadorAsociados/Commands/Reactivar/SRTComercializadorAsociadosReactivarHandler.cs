using core.Contracts;
using core.Exceptions;
using core.Models.SRT;
using AutoMapper;
using MediatR;

namespace core.Features.SRTAsociados.Commands.Reactivar;

public class SRTComercializadorAsociadosReactivarHandler : IRequestHandler<SRTComercializadorAsociadosReactivarCommand, SRTComercializadorAsociadoResponse>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorAsociadosReactivarHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorAsociadoResponse> Handle(SRTComercializadorAsociadosReactivarCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.Repository<SRTComercializadorAsociado>().GetFirstOrDefaultAsync(request.Id);
        if (entity == null)
            throw new NotFoundException($"No existe la asociación con Interno {request.Id}.");

        if (entity.FechaBaja == null)
            throw new BadRequestException("La asociación no se encuentra dada de baja.");

        var usadaEnPolizas = await unitOfWork.Repository<SRTPoliza>().CountAsync(p => p.SRTComercializadorInterno == entity.Interno);
        if (usadaEnPolizas > 0)
            throw new BadRequestException("No se puede reactivar la asociación porque fue utilizada en pólizas.");

        entity.FechaBaja = null;

        await unitOfWork.Repository<SRTComercializadorAsociado>().UpdateAsync(entity);
        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorAsociadoResponse>(entity);
    }
}
