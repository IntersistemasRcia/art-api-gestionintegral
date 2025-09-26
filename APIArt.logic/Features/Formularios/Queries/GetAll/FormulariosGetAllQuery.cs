using APIArt.Vms;
using MediatR;
namespace APIArt.logic.Features.Formularios.Queries.GetAll;

public class FormulariosGetAllQuery : IRequest<IReadOnlyList<FormularioVm>>
{

}
