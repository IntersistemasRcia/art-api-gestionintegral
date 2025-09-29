using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRAR.Queries.GetAll;

public class FormRARGetAllQuery : IRequest<IReadOnlyList<FormularioRARVm>>
{
}
