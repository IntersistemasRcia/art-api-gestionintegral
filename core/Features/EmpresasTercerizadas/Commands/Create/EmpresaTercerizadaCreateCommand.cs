using core.Vms;
using MediatR;

namespace core.Features.EmpresasTercerizadas.Commands.Create;

public class EmpresaTercerizadaCreateCommand : IRequest<EmpresaTercerizadaVm>
{
    public double Cuit { get; set; }

    public int? PresentacionId { get; set; }

    public int? IdEmpresaTercerizada { get; set; }

    public int? IdEstablecimientoEmpresa { get; set; }

    public double? CUIT { get; set; }

    public int? CIIU { get; set; }

    public int? CantidadTrabajadores { get; set; }
}
