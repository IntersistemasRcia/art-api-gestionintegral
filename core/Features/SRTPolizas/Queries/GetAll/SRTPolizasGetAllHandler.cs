using core.Contracts;
using core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using core.Features.SRTPolizas.Specs;
using AutoMapper;
using MediatR;

namespace core.Features.SRTPolizas.Queries.GetAll;

public class SRTPolizasGetAllHandler : IRequestHandler<SRTPolizasGetAllQuery, IReadOnlyList<SRTPolizaVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTPolizasGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<SRTPolizaVm>> Handle(SRTPolizasGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<SRTPoliza>().GetAllAsync(new SRTPolizasSpec(request));

        var data = mapper.Map<List<SRTPolizaVm>>(list);
        foreach (var vm in data)
        {
            if (vm.SRTComercializadorAsociadoInterno == null || vm.SRTComercializadorAsociadoInterno == 0)
            {
                vm.SRTComercializadorAsociadoInterno = null;
                vm.SRTComercializadorAsociadoDescripcion = "Independiente";
            }
        }
        return data;        
    }
}
