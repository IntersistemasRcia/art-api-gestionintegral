using core.Contracts;
using core.Models;
using core.Vms;
using AutoMapper;
using Dapper;
using MediatR;

namespace core.Features.SRTLocalidades.Queries.GetByProvincia;

public class SRTLocalidadesGetByProvinciaHandler : IRequestHandler<SRTLocalidadesGetByProvinciaQuery, List<SRTLocalidadVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SRTLocalidadesGetByProvinciaHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<SRTLocalidadVm>> Handle(SRTLocalidadesGetByProvinciaQuery request, CancellationToken cancellationToken)
    {
        var list = (await _unitOfWork.SqlConnection.QueryAsync<SRTLocalidad>(
            "SELECT * FROM SRTLocalidad WHERE ProvinciaId = @ProvinciaId",
            new { request.ProvinciaId })).ToList();

        return _mapper.Map<List<SRTLocalidadVm>>(list.OrderBy(x => x.Nombre));
    }
}
