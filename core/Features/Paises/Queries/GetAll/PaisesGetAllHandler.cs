using core.Exceptions;
using core.Models;
using core.Vms;
using AutoMapper;
using MediatR;
using core.Contracts;
using Dapper;

namespace core.Features.Paises.Queries.GetAll;

public class PaisesGetAllHandler : IRequestHandler<PaisesGetAllQuery, List<PaisVm>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper mapper;

    public PaisesGetAllHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        this.mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<PaisVm>> Handle(PaisesGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = (await _unitOfWork.SqlConnection.QueryAsync<RefPais>("SELECT * FROM RefPais")).ToList();
        if (list == null || list.Count == 0)
        {
            throw new NotFoundException("No se encontraron Paises");
        }

        return mapper.Map<List<PaisVm>>(list.OrderBy(x => x.Pais));
    }
}
