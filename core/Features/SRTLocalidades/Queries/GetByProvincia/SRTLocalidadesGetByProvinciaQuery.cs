using core.Vms;
using MediatR;

namespace core.Features.SRTLocalidades.Queries.GetByProvincia;

public class SRTLocalidadesGetByProvinciaQuery : IRequest<List<SRTLocalidadVm>>
{
    public int ProvinciaId { get; set; }
}
