using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace core.Features.SRTPolizas.Commands.Modalidad;

public class SRTPolizaAsignarComercializadorAsociadoHandler : IRequestHandler<SRTPolizaAsignarComercializadorAsociadoCommand, SRTPolizaVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SRTPolizaAsignarComercializadorAsociadoHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SRTPolizaVm> Handle(SRTPolizaAsignarComercializadorAsociadoCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SRTPoliza>().GetFirstOrDefaultAsync(request.Interno);

        if (entity == null)
            throw new NotFoundException("SRTPoliza no encontrada");

        if (request.SRTComercializadorAsociadoInterno > 0)
        {
            var comercializadorAsociado = await _unitOfWork.Repository<SRTComercializadorAsociado>().GetFirstOrDefaultAsync(request.SRTComercializadorAsociadoInterno);
            if (comercializadorAsociado == null)
                throw new BadRequestException("SRTComercializadorAsociado no encontrado");

            if (comercializadorAsociado.FechaBaja != null || comercializadorAsociado.DeletedAt != null)
            {
                throw new BadRequestException("SRTComercializadorAsociado con baja lógica");
            }

            if (comercializadorAsociado.SRTComercializadorInterno != entity.SRTComercializadorInterno)
                throw new BadRequestException("El SRTComercializadorAsociado no pertenece al SRTComercializador de la póliza");
        }        

        var historial = _mapper.Map<SRTPolizaHistorial>(entity);
        await _unitOfWork.Repository<SRTPolizaHistorial>().AddAsync(historial, false);

        entity.SRTComercializadorAsociadoInterno = request.SRTComercializadorAsociadoInterno;
        await _unitOfWork.Repository<SRTPoliza>().UpdateAsync(entity);

        await _unitOfWork.CommitAsync();

        return _mapper.Map<SRTPolizaVm>(entity);
    }
}
