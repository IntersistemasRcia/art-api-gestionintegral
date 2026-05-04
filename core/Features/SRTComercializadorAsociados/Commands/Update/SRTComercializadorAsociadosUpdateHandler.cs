using core.Contracts;
using core.Exceptions;
using core.Models.SRT;
using AutoMapper;
using MediatR;

namespace core.Features.SRTAsociados.Commands.Update;

public class SRTComercializadorAsociadosUpdateHandler : IRequestHandler<SRTComercializadorAsociadosUpdateCommand, SRTComercializadorAsociadoResponse>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorAsociadosUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorAsociadoResponse> Handle(SRTComercializadorAsociadosUpdateCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.Repository<SRTComercializadorAsociado>().GetFirstOrDefaultAsync(request.Id);
        if (entity == null)
            throw new NotFoundException($"No existe la asociación con Interno {request.Id}.");

        var usadaEnPolizas = await unitOfWork.Repository<SRTPoliza>().CountAsync(p => p.SRTComercializadorAsociadoInterno == entity.Interno);
        if (usadaEnPolizas > 0)
            throw new BadRequestException("No se puede modificar la asociación porque fue utilizada en pólizas.");

        if (request.Tipo == "Grupo")
        {
            var grupo = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(x => x.Interno == request.AsociadoId);
            if (grupo == null)
                throw new BadRequestException($"No existe el SRTComercializadorGOrganizador con Interno {request.AsociadoId}.");
        }
        else if (request.Tipo == "Organizador")
        {
            var organizador = await unitOfWork.Repository<SRTComercializadorOrganizador>().GetFirstOrDefaultAsync(x => x.Interno == request.AsociadoId);
            if (organizador == null)
                throw new BadRequestException($"No existe el SRTComercializadorOrganizador con Interno {request.AsociadoId}.");
        }

        mapper.Map(request, entity);

        await unitOfWork.Repository<SRTComercializadorAsociado>().UpdateAsync(entity);
        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorAsociadoResponse>(entity);
    }
}
