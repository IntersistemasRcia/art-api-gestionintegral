using APIArt.core.Contracts;
using APIArt.core.Vms;
using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.AfipTransferencias.Queries.GetAll;

public class AfipTransferenciasGetAllQuery : IRequest<Pagination<AfipTransferenciaVm>>, IPagination
{
    public int? Periodo { get; set; }

    public long? CuitContribuyente { get; set; }

    // Paginación
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    //OrderBy
    public string? OrderBy { get; set; }
}
