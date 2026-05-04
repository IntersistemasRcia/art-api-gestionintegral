using core.Vms;
using MediatR;

namespace core.Features.EmpresasTercerizadas.Queries.GetAll;

public class EmpresasTercerizadasGetAllQuery : IRequest<Pagination<EmpresaTercerizadaVm>>
{
    public double Cuit { get; set; }

    public int? PresentacionId { get; set; }

    public int? CIIU { get; set; }

    public int? CantidadTrabajadores { get; set; }

    public int? Skip { get; set; }

    public int? Take { get; set; }
}
