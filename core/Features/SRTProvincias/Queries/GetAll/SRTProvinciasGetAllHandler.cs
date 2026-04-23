using core.Contracts;
using core.Models;
using core.Vms;
using AutoMapper;
using Dapper;
using MediatR;

namespace core.Features.SRTProvincias.Queries.GetAll;

public class SRTProvinciasGetAllHandler : IRequestHandler<SRTProvinciasGetAllQuery, List<SRTProvinciaVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SRTProvinciasGetAllHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<SRTProvinciaVm>> Handle(SRTProvinciasGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = (await _unitOfWork.SqlConnection.QueryAsync<SRTProvincia>("SELECT * FROM SRTProvincias")).ToList();
        
        return _mapper.Map<List<SRTProvinciaVm>>(list.OrderBy(x => x.Nombre));
    }
}
