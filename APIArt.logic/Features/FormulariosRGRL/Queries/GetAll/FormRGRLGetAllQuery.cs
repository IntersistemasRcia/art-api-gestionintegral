using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetAll;

public class FormRGRLGetAllQuery : IRequest<IReadOnlyList<FormularioRGRLVm>>
{
}
