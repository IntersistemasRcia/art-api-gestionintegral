using FluentValidation;

namespace ArtApiGestionIntegral.logic.Features.Denuncias.Commands.Update;

public class DenunciaUpdateValidator : AbstractValidator<DenunciaUpdateCommand>
{
    public DenunciaUpdateValidator()
    {
        RuleFor(x => x.Interno).NotNull().GreaterThan(0);
        RuleFor(x => x.DenunciaNro).NotNull().GreaterThan(0);
        RuleFor(x => x.AfiCodLocalidad)
            .MaximumLength(10);
        RuleFor(x => x.AfiCuil)
            .NotEmpty();
        RuleFor(x => x.AfiDocTipo)
            .MaximumLength(5);
        RuleFor(x => x.AfiDomicilioCalle)
            .MaximumLength(50);
        RuleFor(x => x.AfiDomicilioDpto)
            .MaximumLength(10);
        RuleFor(x => x.AfiDomicilioEntreCalle1)
            .MaximumLength(50);
        RuleFor(x => x.AfiDomicilioEntreCalle2)
            .MaximumLength(50);
        RuleFor(x => x.AfiDomicilioNro)
            .MaximumLength(10);
        RuleFor(x => x.AfiDomicilioPiso)
            .MaximumLength(10);
        RuleFor(x => x.AfiEstadoCivil)
            .MaximumLength(1);
        RuleFor(x => x.AfiNombre)
            .MaximumLength(100);
        RuleFor(x => x.AfiObraSocial)
            .MaximumLength(10);
        RuleFor(x => x.AfiSexo)
            .MaximumLength(1);
        RuleFor(x => x.AfiTelefono)
            .MaximumLength(50);
        RuleFor(x => x.AfieMail)
            .MaximumLength(50)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.AfieMail));
        RuleFor(x => x.Comentario)
            .MaximumLength(501);
        RuleFor(x => x.EmpCodLocalidad)
            .MaximumLength(10);
        RuleFor(x => x.EmpDomicilioCalle)
            .MaximumLength(500);
        RuleFor(x => x.EmpDomicilioDpto)
            .MaximumLength(10);
        RuleFor(x => x.EmpDomicilioEntreCalle1)
            .MaximumLength(50);
        RuleFor(x => x.EmpDomicilioEntreCalle2)
            .MaximumLength(50);
        RuleFor(x => x.EmpDomicilioNro)
            .MaximumLength(10);
        RuleFor(x => x.EmpDomicilioPiso)
            .MaximumLength(10);
        RuleFor(x => x.EmpEstCodLocalidad)
            .MaximumLength(10);
        RuleFor(x => x.EmpEstDomicilioCalle)
            .MaximumLength(50);
        RuleFor(x => x.EmpEstDomicilioDpto)
            .MaximumLength(10);
        RuleFor(x => x.EmpEstDomicilioEntreCalle1)
            .MaximumLength(50);
        RuleFor(x => x.EmpEstDomicilioEntreCalle2)
            .MaximumLength(20);
        RuleFor(x => x.EmpEstDomicilioNro)
            .MaximumLength(10);
        RuleFor(x => x.EmpEstDomicilioPiso)
            .MaximumLength(10);
        RuleFor(x => x.EmpEstEstablecimiento)
            .MaximumLength(100);
        RuleFor(x => x.EmpEstRazonSocial)
            .MaximumLength(100);
        RuleFor(x => x.EmpEstTelefonos)
            .MaximumLength(50);
        RuleFor(x => x.EmpEsteMail)
            .MaximumLength(50)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.EmpEsteMail));
        RuleFor(x => x.EmpOcCodLocalidad)
            .MaximumLength(10);
        RuleFor(x => x.EmpOcDomicilioCalle)
            .MaximumLength(50);
        RuleFor(x => x.EmpOcDomicilioDpto)
            .MaximumLength(10);
        RuleFor(x => x.EmpOcDomicilioEntreCalle1)
            .MaximumLength(50);
        RuleFor(x => x.EmpOcDomicilioEntreCalle2)
            .MaximumLength(50);
        RuleFor(x => x.EmpOcDomicilioNro)
            .MaximumLength(10);
        RuleFor(x => x.EmpOcDomicilioPiso)
            .MaximumLength(10);
        RuleFor(x => x.EmpOcEstablecimiento)
            .MaximumLength(100);
        RuleFor(x => x.EmpOcRazonSocial)
            .MaximumLength(100);
        RuleFor(x => x.EmpOcSubContrato)
            .MaximumLength(1);
        RuleFor(x => x.EmpOcTelefonos)
            .MaximumLength(50);
        RuleFor(x => x.EmpOceMail)
            .MaximumLength(50)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.EmpOceMail));
        RuleFor(x => x.EmpRazonSocial)
            .MaximumLength(100);
        RuleFor(x => x.EmpTelefonos)
            .MaximumLength(100);
        RuleFor(x => x.EmpeMail)
            .MaximumLength(50)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.EmpeMail));
        RuleFor(x => x.OrigenIngreso)
            .MaximumLength(30);
        RuleFor(x => x.SiniestroTipo)
            .MaximumLength(30);
        RuleFor(x => x.TrasladoTipo)
            .MaximumLength(30);
    }
}

