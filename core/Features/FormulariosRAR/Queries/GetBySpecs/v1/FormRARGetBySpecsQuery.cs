using core.Contracts;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace core.Features.FormulariosRAR.Queries.GetBySpecs.v1;

public class FormRARGetBySpecsV1Query : IRequest<Pagination<FormularioRARVm>>, IPagination
{
    public FormRARGetBySpecsV1Query()
    {
    }    

    public List<int>? EmpresasId { get; set; }

    public DateTime? FechaPresentacion { get; set; }

    public int? RefEstablecimientoId { get; set; }

    public bool? SoloVigentes { get; set; }

    // Paginación (implementa IPagination)
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    // Order
    public string? OrderBy { get; set; }

    [JsonIgnore]
    [BindNever]
    public string? RolName { get; set; }
}
