using AutoMapper;
using core.Contracts;
using core.Features.VEmpleadorSiniestrosInstancias.Queries.GetByDenuncia;
using core.Features.VEmpleadorSiniestrosInstancias.Specs;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.VEmpleadorSiniestrosInstancias.Queries.GetByDenuncia;

public class VEmpleadorSiniestrosInstanciasGetByDenunciaHandler : IRequestHandler<VEmpleadorSiniestrosInstanciasGetByDenunciaQuery, IReadOnlyList<VSiniestrosEmpleadorInstanciaVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public VEmpleadorSiniestrosInstanciasGetByDenunciaHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<VSiniestrosEmpleadorInstanciaVm>> Handle(VEmpleadorSiniestrosInstanciasGetByDenunciaQuery request, CancellationToken cancellationToken)
    {
        var spec = new VEmpleadorSiniestrosInstanciasSpec(request.DenunciaNro);
        var records = await _unitOfWork.Repository<VSiniestrosEmpleadorInstancia>().GetAllAsync(spec);

        if (records == null || records.Count == 0)
        {
            return new List<VSiniestrosEmpleadorInstanciaVm>();
        }

        return _mapper.Map<IReadOnlyList<VSiniestrosEmpleadorInstancia>, IReadOnlyList<VSiniestrosEmpleadorInstanciaVm>>(records);
    }
}
