using APIArt.core.Contracts;
using APIArt.core.Helpers;
using APIArt.core.Models;
using APIArt.core.Vms;
using APIArt.logic.Features.Localidades.Specs;
using ArtApiGestionIntegral.logic.Features.Localidades.Queries.GetByCodigo;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.Localidades.Queries.GetByCodigo;

public class LocalidadesGetByCodigoHandler : IRequestHandler<LocalidadesGetByCodigoQuery, LocalidadVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public LocalidadesGetByCodigoHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<LocalidadVm> Handle(LocalidadesGetByCodigoQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<RefLocalidad>().GetFirstOrDefaultAsync(new LocalidadesSpecs(request));
        if (record == null)
        {
            throw new KeyNotFoundException($"No se encontró localidad para el código {request.Codigo}.");
        }

        record.TrimAllStrings();

        return _mapper.Map<LocalidadVm>(record);
    }
}
