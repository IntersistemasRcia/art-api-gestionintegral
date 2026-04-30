using core.Vms;
using MediatR;

namespace core.Features.AvisosObra.Queries.GetUltimos;

public class AvisosObraGetUltimosQuery : IRequest<IReadOnlyList<AvisoObraVm>>
{
    public double Cuit { get; set; }

    public short? ObraNumero { get; set; }

    public int? ObraSecuencia { get; set; }

    public int? Skip { get; set; }

    public int? Take { get; set; }
}
