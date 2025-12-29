using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.Prestadores.Queries.GetByCuit;

public class PrestadoresGetByCuitHandler : IRequestHandler<PrestadoresGetByCuitQuery, PrestadorVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PrestadoresGetByCuitHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PrestadorVm> Handle(PrestadoresGetByCuitQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<RefPrestador>().GetFirstOrDefaultAsync(x => x.CUIT == request.CUIT);
        if (record is null)
        {
            throw new KeyNotFoundException($"No se encontró prestador con CUIT {request.CUIT}");
        }

        var data = _mapper.Map<PrestadorVm>(record);
        data.RazonSocial = (await _unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == data.CUIT)).RazonSocial ?? string.Empty;

        return data;
    }
}
