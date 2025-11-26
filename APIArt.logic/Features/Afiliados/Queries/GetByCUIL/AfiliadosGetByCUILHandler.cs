using APIArt.core.Contracts;
using APIArt.core.Helpers;
using APIArt.core.Models;
using APIArt.core.Vms;
using APIArt.logic.Features.Afiliados.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.Afiliados.Queries.GetByCUIL;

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
