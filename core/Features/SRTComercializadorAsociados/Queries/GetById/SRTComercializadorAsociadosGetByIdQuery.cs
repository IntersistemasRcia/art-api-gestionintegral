using core.Features.SRTAsociados;
using MediatR;

namespace core.Features.SRTComercializadorAsociados.Queries.GetById;

public class SRTComercializadorAsociadosGetByIdQuery : IRequest<SRTComercializadorAsociadoResponse?>
{
    public int Id { get; set; }

    public SRTComercializadorAsociadosGetByIdQuery(int id)
    {
        Id = id;
    }
}
