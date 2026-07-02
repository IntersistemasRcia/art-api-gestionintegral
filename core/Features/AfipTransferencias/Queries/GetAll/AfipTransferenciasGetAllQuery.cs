using core.Contracts;
using core.Vms;
using ArtApiGestionIntegral.core.Vms;
using MediatR;
using System.Text.Json.Serialization;

namespace core.Features.AfipTransferencias.Queries.GetAll;

public class AfipTransferenciasGetAllQuery : IRequest<Pagination<AfipTransferenciaVm>>, IPagination
{
    public int? Periodo { get; set; }

    public long? CuitContribuyente { get; set; }

    public long? FechaProceso { get; set; }

    // Paginación
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    //OrderBy
    public string? OrderBy { get; set; }

    [JsonIgnore]
    //[BindNever]
    public DateTime? PrimerDia { get; set; }

    [JsonIgnore]
    public DateTime? UltimoDia { get; set; }
}
