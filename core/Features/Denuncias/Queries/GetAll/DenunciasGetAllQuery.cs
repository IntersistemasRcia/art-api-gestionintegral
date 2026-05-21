using core.Contracts;
using core.Models.Denuncias;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace core.Features.Denuncias.Queries.GetAll;

public class DenunciasGetAllQuery : IRequest<Pagination<DenunciaGetAllVm>>, IPagination
{
    public List<long>? EmpCuit { get; set; }

    public string? Estado { get; set; }

    public DenunciaTipoFiltro Tipo { get; set; } = DenunciaTipoFiltro.Todas;
    // Paginación (implementa IPagination)
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;

    public string? OrderBy { get; set; }

    [JsonIgnore]
    [BindNever]
    public string? RolName { get; set; }
}
