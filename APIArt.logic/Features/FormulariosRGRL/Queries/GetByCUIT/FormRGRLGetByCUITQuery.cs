using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;

public class FormRGRLGetByCUITQuery : IRequest<IReadOnlyList<FormularioRGRLVm>>
{
    public FormRGRLGetByCUITQuery(double cuit)
    {
        CUIT = cuit;
    }

    public double? CUIT { get; set; }
}
