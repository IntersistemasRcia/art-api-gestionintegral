using core.Contracts;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace core.Features.VEmpleadorDDJJ.Queries.GetAll;

public class VEmpleadorDDJJGetAllQuery : IRequest<Pagination<VEmpleadorDDJJVm>>, IPagination
{
    public List<long>? CUIT { get; set; }

    //public string? Rol { get; set; }

    public int PageIndex { get; set; } = 1;

    public int PageSize { get; set; } = 10;

    public string OrderBy { get; set; } = string.Empty;

    [JsonIgnore]
    [BindNever]
    public string? RolName { get; set; }
}
