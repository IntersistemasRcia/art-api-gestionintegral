using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.Paises.Queries.GetByCodigo;

public class PaisesGetByCodigoHandler : IRequestHandler<PaisesGetByCodigoQuery, PaisVm>
{
    private IUnitOfWork unitOfWork;
    private IMapper mapper;

    public PaisesGetByCodigoHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<PaisVm> Handle(PaisesGetByCodigoQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<RefPais>().GetFirstOrDefaultAsync(request.Codigo);
        if (record == null)
        {
            throw new KeyNotFoundException($"No se encontraro Pais {request.Codigo}");
        }

        return mapper.Map<PaisVm>(record);
    }
}
