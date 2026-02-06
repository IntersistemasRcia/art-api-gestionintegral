using APIArt.core.Contracts;
using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Establecimientos.Queries.GetByEmpresa;

public class EstablecimientosGetByEmpresaParam
{
    public bool? Activos { get; set; }
}

public class EstablecimientosGetByEmpresaQuery : EstablecimientosGetByEmpresaParam, IRequest<IReadOnlyList<EstablecimientoVm>>
{
    public required double CUIT { get; set; }
}

public class EstablecimientosGetByEmpresaQueryBuilder() : IBuilder<EstablecimientosGetByEmpresaQuery>
{
    private bool? activos;
    private double cuit;

    public EstablecimientosGetByEmpresaQueryBuilder(EstablecimientosGetByEmpresaParam param) : this()
        => WithActivos(param.Activos);

    public EstablecimientosGetByEmpresaQueryBuilder WithActivos(bool? activos)
    {
        this.activos = activos;
        return this;
    }
    public EstablecimientosGetByEmpresaQueryBuilder WithCUIT(double cuit)
    {
        this.cuit = cuit;
        return this;
    }

    public EstablecimientosGetByEmpresaQuery Build() => new() { CUIT = cuit, Activos = activos };
}