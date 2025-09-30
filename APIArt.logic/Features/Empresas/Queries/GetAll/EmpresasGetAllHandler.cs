using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Features.Empresas.Queries.GetAll;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.core.Features.RefEmpleadores.Queries.GetAll;

public class EmpresasGetAllHandler : IRequestHandler<EmpresasGetAllQuery, IReadOnlyList<EmpresaVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EmpresasGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<EmpresaVm>> Handle(EmpresasGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await _unitOfWork.Repository<RefEmpleador>().GetAllAsync();
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron RefEmpleadores");

        return _mapper.Map<List<EmpresaVm>>(list);
    }
}
