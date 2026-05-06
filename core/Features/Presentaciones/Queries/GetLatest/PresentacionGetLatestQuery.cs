using core.Contracts;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace core.Features.Presentaciones.Queries.GetLatest;

public class PresentacionGetLatestQuery : IRequest<Pagination<PresentacionVm>>, IPagination
{
    public List<double>? EmpleadorCuit { get; set; }

    [JsonIgnore]
    [BindNever]
    public string? Rol { get; set; }

    // Paginación (implementa IPagination)
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    public PresentacionGetLatestQuery(List<double>? empleadorCuit)
    {
        EmpleadorCuit = empleadorCuit;
    }
}
