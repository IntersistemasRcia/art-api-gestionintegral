using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace core.Features.Denuncias.Queries.GetDenunciaEvolucionId;

public class DenunciaEvolucionesIdQuery : IRequest<DenunciaInstanciaVm>
{
    public int Denuncia { get; set; }
    public int Interno { get; set; }

    public DenunciaEvolucionesIdQuery(int interno, int denuncia)
    {
        Interno = interno;
        Denuncia = denuncia;
    }
}
