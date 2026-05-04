using AutoMapper;
using core.Contracts;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.EmpresasTercerizadas.Queries.GetById;

public class EmpresaTercerizadaGetByIdHandler
    : IRequestHandler<EmpresaTercerizadaGetByIdQuery, EmpresaTercerizadaVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EmpresaTercerizadaGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EmpresaTercerizadaVm?> Handle(
        EmpresaTercerizadaGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<SvccEmpresaTercerizadum>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id);

        if (record == null)
            return null;

        return _mapper.Map<EmpresaTercerizadaVm>(record);
    }
}
