using APIArt.core.Vms;
using MediatR;

namespace APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;

public class FormulariosRGRLGetByCUITQuery : IRequest<IReadOnlyList<FormularioRGRLVm>>
{
    public FormulariosRGRLGetByCUITQuery(double cuit)
    {
        CUIT = cuit;
    }

    public double? CUIT { get; set; }
}
