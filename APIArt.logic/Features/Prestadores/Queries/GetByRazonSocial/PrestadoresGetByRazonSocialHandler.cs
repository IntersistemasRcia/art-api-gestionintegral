using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.Prestadores.Queries.GetByRazonSocial;

public class PrestadoresGetByRazonSocialHandler : IRequestHandler<PrestadoresGetByRazonSocialQuery, IReadOnlyCollection<PrestadorVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PrestadoresGetByRazonSocialHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<PrestadorVm>> Handle(PrestadoresGetByRazonSocialQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<RefPrestador>().GetAllAsync(x => x.NombreFantasia.Contains(request.RazonSocial));
        if (list is null || !list.Any())
        {
            return Array.Empty<PrestadorVm>();
        }

        var data = _mapper.Map<IReadOnlyCollection<PrestadorVm>>(list);
        foreach (var item in data)
        {
            item.RazonSocial = (await _unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == item.CUIT)).RazonSocial ?? string.Empty;
        }

        return data;
    }
}
