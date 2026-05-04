using core.Vms;
using MediatR;

namespace core.Features.Sustancias.Queries.GetById;

public class SustanciaGetByIdQuery : IRequest<SustanciaVm?>
{
    public int Id { get; set; }

    public SustanciaGetByIdQuery(int id)
    {
        Id = id;
    }
}
