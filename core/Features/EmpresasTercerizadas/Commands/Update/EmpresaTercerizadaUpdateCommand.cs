using core.Vms;
using MediatR;

namespace core.Features.EmpresasTercerizadas.Commands.Update;

public class EmpresaTercerizadaUpdateCommand : IRequest<EmpresaTercerizadaVm>
{
    public int Id { get; set; }

    public int? IdEmpresaTercerizada { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public double? CUIT { get; set; }

    public int? CIIU { get; set; }

    public int? CantidadTrabajadores { get; set; }
}
