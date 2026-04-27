using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace core.Features.Denuncias.Queries.GetDenunciasEvoluciones;

public class DenunciaEvolucionesQuery : IRequest<IReadOnlyList<DenunciaInstanciaVm>>
{
    public int DenunciaId { get; set; }

    public DenunciaEvolucionesQuery(int denunciaId)
    {
        DenunciaId = denunciaId;
    }
}
