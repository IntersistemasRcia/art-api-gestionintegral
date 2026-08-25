using core.Contracts;
using core.Models;
using core.Vms;
using core.Features.EmpleadorTrabajadores.Specs;
using core.Exceptions;
using AutoMapper;
using MediatR;
using Dapper;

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
        //alRecords = await _unitOfWork.Repository<EmpleadorTrabajador>().CountAsync(x => x.CUIT == request.CUIL && request.Periodos.Contains(x.Periodo));       

        //var listaCompleta = await _unitOfWork.Repository<EmpleadorTrabajador>().GetAllAsync(x => x.CUIT == request.CUIL && request.Periodos.Contains(x.Periodo)) ;
        var parameters = new DynamicParameters();
        parameters.Add("@CUIT", request.CUIL);

        // Construir dinámicamente los parámetros para cada período
        var periodosPlaceholders = string.Join(",", request.Periodos.Select((_, index) => $"@Periodo{index}"));
        for (int i = 0; i < request.Periodos.Count; i++)
        {
            parameters.Add($"@Periodo{i}", request.Periodos[i]);
        }

        var query = $@"WITH Trabajadores AS
            (
                SELECT *,
                        ROW_NUMBER() OVER
                        (
                            PARTITION BY CUIL
                            ORDER BY CUIL, Periodo DESC, OrigenTipo
                        ) AS RN
                FROM EmpleadorTrabajadores
                WHERE CUIT = @CUIT
                    AND Periodo IN ({periodosPlaceholders})
            )
            SELECT *
            FROM Trabajadores
            WHERE RN = 1";

        var listaCompleta = await _unitOfWork.SqlConnection.QueryAsync<EmpleadorTrabajador>(query, parameters);

        if (!listaCompleta.Any())
            throw new NotFoundException("No se encontraron trabajadores");

        var distinctList = listaCompleta.DistinctBy(x => x.CUIL).ToList();

        if (request.PageSize == 0)
        {
            request.PageSize = distinctList.Count;
            request.PageIndex = 1;
        }
        //var list = await _unitOfWork.Repository<EmpleadorTrabajador>().GetAllAsync(new EmpleadorTrabajadoresSpec(request));
        var totalRecords = distinctList.Count;
        
        var data = _mapper.Map<List<EmpleadorTrabajadorVm>>(distinctList);
        data = data.Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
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

        return new Pagination<EmpleadorTrabajadorVm>()
        {
            Count = totalRecords,
            Data = data,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize
        };
    }
}
