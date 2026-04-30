using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace core.Features.Denuncias.Queries.GetDenunciaEvolucionId;

public class DenunciaEvolucionesIdQuery : IRequest<DenunciaInstanciaVm>
{
    public int DenunciaNro { get; set; }
    public int Interno { get; set; }

    public DenunciaEvolucionesIdQuery(int interno, int denunciaNro)
    {
        Interno = interno;
        DenunciaNro = denunciaNro;
    }
}
