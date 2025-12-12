using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Paises.Queries.GetByCodigo;

public class PaisesGetByCodigoQuery : IRequest<PaisVm>
{
    public int Codigo { get; set; }

    public PaisesGetByCodigoQuery(int codigo)
    {
        Codigo = codigo;
    }
}
