using core.Contracts;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace core.Features.FormulariosRGRL.Queries.GetBySpecs.v1;

public class FormRGRLGetBySpecsV1Query : IRequest<Pagination<FormularioRGRLVm>>, IPagination
{
    public FormRGRLGetBySpecsV1Query()
    {
    }

    public List<int>? EmpresasId { get; set; }

    public bool? SoloCompletados { get; set; } = false;

    public bool? SoloVigentes { get; set; }

    // Paginación
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    // Order
    public string? OrderBy { get; set; }

    [JsonIgnore]
    [BindNever]
    public string? RolName { get; set; }
}
