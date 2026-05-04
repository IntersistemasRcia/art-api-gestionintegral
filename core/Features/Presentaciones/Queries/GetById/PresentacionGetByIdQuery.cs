using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Queries.GetById;

public class PresentacionGetByIdQuery : IRequest<PresentacionVm?>
{
    public int Id { get; set; }

    public PresentacionGetByIdQuery(int id)
    {
        Id = id;
    }
}
