using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.EmpresasTercerizadas.Commands.Delete;

public class EmpresaTercerizadaDeleteHandler
    : IRequestHandler<EmpresaTercerizadaDeleteCommand, EmpresaTercerizadaVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EmpresaTercerizadaDeleteHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EmpresaTercerizadaVm> Handle(
        EmpresaTercerizadaDeleteCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccEmpresaTercerizadum>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id)
            ?? throw new NotFoundException($"No existe la Empresa Tercerizada {request.Id}");

        var presentacionId = entity.PresentacionInterno ?? 0;
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == presentacionId);

        if (presentacion == null || presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");

        var vm = _mapper.Map<EmpresaTercerizadaVm>(entity);

        _unitOfWork.Repository<SvccEmpresaTercerizadum>().Delete(entity);
        await _unitOfWork.CommitAsync();

        return vm;
    }
}
