using FluentValidation;

namespace SoftCep.Application.Validators
{
    public class ConsultarCepValidator : AbstractValidator<string>
    {
        public ConsultarCepValidator()
        {
            RuleFor(cep => cep)
                .NotEmpty().WithMessage("CEP é obrigatório.")
                .Matches(@"^\d{8}$").WithMessage("CEP deve conter 8 dígitos numéricos (sem traço).");
        }
    }
}
