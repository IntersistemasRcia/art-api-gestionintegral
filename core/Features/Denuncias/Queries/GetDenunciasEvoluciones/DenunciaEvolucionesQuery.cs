using ArtApiGestionIntegral.core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace core.Features.Denuncias.Queries.GetDenunciasEvoluciones;

public class DenunciaEvolucionesQuery : IRequest<IReadOnlyList<DenunciaInstanciaVm>>
{
    [JsonIgnore]
    [BindNever]
    public int DenunciaNro { get; set; }

    public string? Tipo { get; set; }

    public string? AutorizacionEstado { get; set; }

    public bool VerTodas { get; set; } = false;

    [JsonIgnore]
    [BindNever]
    public List<string>? CreatedBy { get; set; }
}
