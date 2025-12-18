using APIArt.core.Contracts;
using APIArt.core.Helpers;
using APIArt.core.Models;
using APIArt.core.Vms;
using APIArt.logic.Features.Localidades.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.Localidades.Queries.GetByNombre;

public class LocalidadesGetByNombreHandler : IRequestHandler<LocalidadesGetByNombreQuery, IReadOnlyList<LocalidadVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public LocalidadesGetByNombreHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<LocalidadVm>> Handle(LocalidadesGetByNombreQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<RefLocalidad>().GetAllAsync(new LocalidadesSpecs(request));
        if (list == null || !list.Any())
        {
            throw new KeyNotFoundException($"No se encontraron localidades con nombre {request.Nombre}.");
        }

        foreach (var item in list)
        {
            item.TrimAllStrings();
        }

        return _mapper.Map<IReadOnlyList<LocalidadVm>>(list.OrderBy(x => x.Nombre));
    }
}
