using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.EmpleadorTrabajadores.Queries;

public class EmpleadorTrabajadoresGetByCUILHandler : IRequestHandler<EmpleadorTrabajadoresGetByCUILQuery, IReadOnlyCollection<EmpleadorTrabajadorVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public EmpleadorTrabajadoresGetByCUILHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<IReadOnlyCollection<EmpleadorTrabajadorVm>> Handle(EmpleadorTrabajadoresGetByCUILQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<EmpleadorTrabajador>().GetAllAsync(x => x.CUIL == request.CUIL);
        if (!list.Any())
            return [];

        var data = _mapper.Map<List<EmpleadorTrabajadorVm>>(list);

        foreach (var item in data)
        {
            var refDato = _cacheService.Get<ReferenteDato>($"ReferenteDato_{item.CUIT}");
            if (refDato == null)
            {
                refDato = await _unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == item.CUIT);
                if (refDato != null)
                {
                    _cacheService.Set($"ReferenteDato_{item.CUIT}", refDato, 10);
                }
            }
            item.EmpresaRazonSocial = refDato?.RazonSocial ?? string.Empty;
        }

        return data;
    }
}
