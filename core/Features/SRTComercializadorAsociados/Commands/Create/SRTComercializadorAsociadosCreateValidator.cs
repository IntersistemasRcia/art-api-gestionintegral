using FluentValidation;

namespace core.Features.SRTAsociados.Commands.Create;

public class SRTComercializadorAsociadosCreateValidator : AbstractValidator<SRTComercializadorAsociadosCreateCommand>
{
    public SRTComercializadorAsociadosCreateValidator()
    {
        RuleFor(x => x.SRTComercializadorInterno).GreaterThan(0);
        RuleFor(x => x.Tipo).NotEmpty().Must(t => t == "Grupo" || t == "Organizador").WithMessage("Tipo debe ser 'Grupo' u 'Organizador'.");
        RuleFor(x => x.AsociadoId).GreaterThan(0);
    }
}
