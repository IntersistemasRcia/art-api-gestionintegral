using APIArt.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.Localidades.Queries.GetByCodigo;

public class LocalidadesGetByCodigoQuery : IRequest<LocalidadVm>
{
    public int Codigo { get; set; }
}
