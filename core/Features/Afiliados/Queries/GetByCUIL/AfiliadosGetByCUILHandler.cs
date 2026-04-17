using core.Contracts;
using core.Helpers;
using core.Models;
using core.Vms;
using core.Features.Afiliados.Specs;
using AutoMapper;
using MediatR;

namespace core.Features.Afiliados.Queries.GetByCUIL;

public class AfiliadosGetByCUILHandler : IRequestHandler<AfiliadosGetByCUILQuery, AfiliadoVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AfiliadosGetByCUILHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AfiliadoVm> Handle(AfiliadosGetByCUILQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<AfiliadoDato>().GetFirstOrDefaultAsync(new AfiliadosSpecs(request));

        if (record == null)
        {
            throw new KeyNotFoundException($"Afiliado con CUIL {request.CUIL} no encontrado.");
        }

        record.TrimAllStrings();

        return _mapper.Map<AfiliadoVm>(record);
    }
}
