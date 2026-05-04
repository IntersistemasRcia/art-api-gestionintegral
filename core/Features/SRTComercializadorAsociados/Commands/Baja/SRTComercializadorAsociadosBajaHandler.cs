using core.Contracts;
using core.Exceptions;
using core.Models.SRT;
using AutoMapper;
using MediatR;

namespace core.Features.SRTAsociados.Commands.Baja;

public class SRTComercializadorAsociadosBajaHandler : IRequestHandler<SRTComercializadorAsociadosBajaCommand, SRTComercializadorAsociadoResponse>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorAsociadosBajaHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorAsociadoResponse> Handle(SRTComercializadorAsociadosBajaCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.Repository<SRTComercializadorAsociado>().GetFirstOrDefaultAsync(request.Id);
        if (entity == null)
            throw new NotFoundException($"No existe la asociación con Interno {request.Id}.");

        if (entity.FechaBaja != null)
            throw new BadRequestException("La asociación ya se encuentra dada de baja.");

        var usadaEnPolizas = await unitOfWork.Repository<SRTPoliza>().CountAsync(p => p.SRTComercializadorAsociadoInterno == entity.Interno);
        if (usadaEnPolizas > 0)
            throw new BadRequestException("No se puede modificar o eliminar esta asociación porque ya está siendo utilizada en una Póliza");

        entity.FechaBaja = DateTime.Now;

        await unitOfWork.Repository<SRTComercializadorAsociado>().UpdateAsync(entity);
        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorAsociadoResponse>(entity);
    }
}
