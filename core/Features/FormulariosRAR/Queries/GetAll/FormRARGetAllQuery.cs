using core.Vms;
using MediatR;

namespace core.Features.FormulariosRAR.Queries.GetAll;

public class FormRARGetAllQuery : IRequest<IReadOnlyList<FormularioRARVm>>
{
}
