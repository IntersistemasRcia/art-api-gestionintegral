using core.Contracts;
using core.Helpers;
using core.Models;
using core.Vms;
using core.Features.Empresas.Specs;
using AutoMapper;
using MediatR;

namespace core.Features.Empresas.Queries.GetById;

public class EmpresasGetByIdHandler : IRequestHandler<EmpresasGetByIdQuery, EmpresaVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EmpresasGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EmpresaVm> Handle(EmpresasGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<ReferenteDato>()
            .GetFirstOrDefaultAsync(new EmpresaSpec(request));

        if (record == null)
            throw new KeyNotFoundException($"No se encuentra Empresas con Interno {request.Id}");

        record.TrimAllStrings();

        return _mapper.Map<EmpresaVm>(record);
    }
}
