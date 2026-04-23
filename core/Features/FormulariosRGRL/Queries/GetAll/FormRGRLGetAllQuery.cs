using core.Vms;
using MediatR;

namespace core.Features.FormulariosRGRL.Queries.GetAll;

public class FormRGRLGetAllQuery : IRequest<IReadOnlyList<FormularioRGRLVm>>
{
}
