using APIArt.core.Contracts;
using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Establecimientos.Queries.GetById;

public class EstablecimientosGetByIdParam
{
    public bool? Activos { get; set; }
}

public class EstablecimientosGetByIdQuery : EstablecimientosGetByIdParam, IRequest<EstablecimientoVm>
{
    public required int Id { get; set; }
}

public class EstablecimientosGetByIdQueryBuilder() : IBuilder<EstablecimientosGetByIdQuery>
{
    public int id;
    public bool? activos;

    public EstablecimientosGetByIdQueryBuilder(EstablecimientosGetByIdParam param) : this()
        => WithActivos(param.Activos);

    public EstablecimientosGetByIdQueryBuilder WithId(int id)
    {
        this.id = id;
        return this;
    }
    public EstablecimientosGetByIdQueryBuilder WithActivos(bool? activos)
    {
        this.activos = activos;
        return this;
    }

    public EstablecimientosGetByIdQuery Build() => new()
    {
        Id = id,
        Activos = activos,
    };
}