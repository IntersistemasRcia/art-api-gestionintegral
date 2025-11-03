using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Features.Empresas.Queries.GetAll;
using APIArt.core.Models;
using APIArt.core.Specification;
using APIArt.core.Vms;
using APIArt.logic.Features.Empresas.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.core.Features.Empresas.Queries.GetAll;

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
        var list = await _unitOfWork.Repository<ReferenteDato>().GetAllAsync(new EmpresaSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron Empresas");

        //foreach (var item in list)
        //{
        //    var refEmpleador = await _unitOfWork.Repository<RefEmpleador>().GetFirstOrDefaultAsync(new BaseSpecification<RefEmpleador>(x => x.CUIT == item.CUIT));
        //    if 
        //}

        return _mapper.Map<List<EmpresaVm>>(list.OrderBy(x => x.RazonSocial));
    }
}
