using core.Contracts;
using core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using core.Features.SRTPolizas.Specs;
using AutoMapper;
using MediatR;

namespace core.Features.SRTPolizas.Queries.GetAllAcotado;

public class SRTPolizasGetAllAcotadoHandler : IRequestHandler<SRTPolizasGetAllAcotadoQuery, IReadOnlyList<SRTPolizaAcotadoVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTPolizasGetAllAcotadoHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<SRTPolizaAcotadoVm>> Handle(SRTPolizasGetAllAcotadoQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<SRTPoliza>().GetAllAsync(new SRTPolizasSpec(request));

        var data = mapper.Map<List<SRTPolizaAcotadoVm>>(list);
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
