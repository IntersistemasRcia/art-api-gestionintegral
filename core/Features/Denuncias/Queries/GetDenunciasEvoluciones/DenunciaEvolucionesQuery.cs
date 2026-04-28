using ArtApiGestionIntegral.core.Vms;
using MediatR;
using System.Text.Json.Serialization;

namespace core.Features.Denuncias.Queries.GetDenunciasEvoluciones;

public class DenunciaEvolucionesQuery : IRequest<IReadOnlyList<DenunciaInstanciaVm>>
{
    [JsonIgnore]
    public int DenunciaId { get; set; }

    public string? Tipo { get; set; }

    public string? AutorizacionEstado { get; set; }

    public string? Rol { get; set; }
}
