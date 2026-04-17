using core.Contracts;
using core.Models.SRT;
using AutoMapper;
using MediatR;
using core.Exceptions;

namespace core.Features.SRTAsociados.Commands.Create;

public class SRTComercializadorAsociadosCreateHandler : IRequestHandler<SRTComercializadorAsociadosCreateCommand, SRTComercializadorAsociadoResponse>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorAsociadosCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorAsociadoResponse> Handle(SRTComercializadorAsociadosCreateCommand request, CancellationToken cancellationToken)
    {
        var comercializador = await unitOfWork.Repository<SRTComercializador>().GetFirstOrDefaultAsync(x => x.Interno == request.SRTComercializadorInterno);
        if (comercializador == null)
            throw new BadRequestException($"No existe el SRTComercializador con Interno {request.SRTComercializadorInterno}.");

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

        var existingAsociado = await unitOfWork.Repository<SRTComercializadorAsociado>().GetFirstOrDefaultAsync(x =>
            x.SRTComercializadorInterno == request.SRTComercializadorInterno &&
            x.Tipo == request.Tipo &&
            x.AsociadoId == request.AsociadoId);
        if (existingAsociado != null)
        {
            throw new BadRequestException($"Ya existe un SRTComercializadorAsociado con SRTComercializadorInterno {request.SRTComercializadorInterno}, Tipo {request.Tipo} y AsociadoId {request.AsociadoId}.");
        }

        var entity = mapper.Map<SRTComercializadorAsociado>(request);

        await unitOfWork.Repository<SRTComercializadorAsociado>().AddAsync(entity);

        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorAsociadoResponse>(entity);
    }
}
