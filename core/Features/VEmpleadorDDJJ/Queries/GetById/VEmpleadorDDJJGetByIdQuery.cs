using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text.Json.Serialization;

namespace core.Features.VEmpleadorDDJJ.Queries.GetById;

public class VEmpleadorDDJJGetByIdQuery : IRequest<VEmpleadorDDJJVm>
{
    [JsonIgnore]
    [BindNever]
    public int Id { get; set; }

    public VEmpleadorDDJJGetByIdQuery(int id)
    {
        Id = id;
    }
}
