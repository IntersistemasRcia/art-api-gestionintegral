using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Establecimientos.Queries.GetByEmpresa;

public class EstablecimientosGetByEmpresaQuery : IRequest<IReadOnlyList<EstablecimientoVm>>
{
    public EstablecimientosGetByEmpresaQuery(double cuit)
    {
        CUIT = cuit;
    }

    public double CUIT { get; set; }
}
