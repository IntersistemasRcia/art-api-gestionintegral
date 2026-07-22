using core.Contracts;
using core.Models;
using core.Vms;
using core.Features.EmpleadorTrabajadores.Specs;
using core.Exceptions;
using AutoMapper;
using MediatR;

namespace core.Features.EmpleadorTrabajadores.Queries.GetByCUIT;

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
        var totalRecords = await _unitOfWork.Repository<EmpleadorTrabajador>().CountAsync(x => x.CUIT == request.CUIL && request.Periodos.Contains(x.Periodo));

        if (request.PageSize == 0)
        {
            request.PageSize = totalRecords;
            request.PageIndex = 1;
        }


        var list = await _unitOfWork.Repository<EmpleadorTrabajador>().GetAllAsync(new EmpleadorTrabajadoresSpec(request)) ;
        if (!list.Any())
            throw new NotFoundException("No se encontraron trabajadores");

        var distinctList = list.DistinctBy(x => x.CUIL).ToList();
        var data = _mapper.Map<List<EmpleadorTrabajadorVm>>(distinctList);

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
