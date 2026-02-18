using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Vms;
using ArtApiGestionIntegral.logic.Features.EmpleadorTrabajadores.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.EmpleadorTrabajadores.Queries.GetByCUIT;

public class EmpleadorTrabajadoresGetByCUITHandler : IRequestHandler<EmpleadorTrabajadoresGetByCUITQuery, Pagination<EmpleadorTrabajadorVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;

    public EmpleadorTrabajadoresGetByCUITHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cacheService = cacheService;
    }

    public async Task<Pagination<EmpleadorTrabajadorVm>> Handle(EmpleadorTrabajadoresGetByCUITQuery request, CancellationToken cancellationToken)
    {
        var totalRecords = await _unitOfWork.Repository<EmpleadorTrabajador>().CountAsync(x => x.CUIT == request.CUIL && x.Periodo == request.Perido);

        var list = await _unitOfWork.Repository<EmpleadorTrabajador>().GetAllAsync(new EmpleadorTrabajadoresSpec(request)) ;
        if (!list.Any())
            return new Pagination<EmpleadorTrabajadorVm>()
            {
                Count = 0,
                Data = new List<EmpleadorTrabajadorVm>(),
                Index = 0,
                Size = 0
            };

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

            item.Nombre = (await _unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == item.CUIL))?.RazonSocial ?? string.Empty;

        }

        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);

        return new Pagination<EmpleadorTrabajadorVm>()
        {
            Count = totalRecords,
            Data = data,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize
        };
    }
}
