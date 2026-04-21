using FluentValidation;

namespace core.Features.SRTPolizas.Commands.Modalidad;

public class SRTPolizaAsignarComercializadorAsociadoValidator : AbstractValidator<SRTPolizaAsignarComercializadorAsociadoCommand>
{
    public SRTPolizaAsignarComercializadorAsociadoValidator()
    {
        RuleFor(x => x.SRTComercializadorAsociadoInterno).NotNull().GreaterThan(0).WithMessage("SRTComercializadorAsociadoInterno debe ser mayor a 0");
    }
}
