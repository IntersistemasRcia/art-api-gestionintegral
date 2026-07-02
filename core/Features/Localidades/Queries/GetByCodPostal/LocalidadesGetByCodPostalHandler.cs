using core.Contracts;
using core.Helpers;
using core.Models;
using core.Vms;
using core.Features.Localidades.Specs;
using AutoMapper;
using MediatR;
using Dapper;

namespace core.Features.Localidades.Queries.GetByCodPostal;

public class LocalidadesGetByCodPostalHandler : IRequestHandler<LocalidadesGetByCodPostalQuery, IReadOnlyCollection<LocalidadVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public LocalidadesGetByCodPostalHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<LocalidadVm>> Handle(LocalidadesGetByCodPostalQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<RefLocalidad>().GetAllAsync(new LocalidadesSpecs(request));
        if (list == null || !list.Any())
        {
            throw new KeyNotFoundException($"No se encontraron localidades para el código postal {request.CodPostal}.");
        }

        foreach (var item in list)
        {
            if (item.Provincia.HasValue)
            {
                item.SRTProvincia = await _unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<SRTProvincia>("SELECT * FROM SRTProvincias WHERE Interno = @Id", new { Id = item.Provincia });
            }
            
            item.TrimAllStrings();
        }

        return _mapper.Map<IReadOnlyCollection<LocalidadVm>>(list.OrderBy(x => x.Nombre));
    }
}
