using FluentValidation;
using SoftCep.Application.DTOs;

public class CepByAddressRequestValidator : AbstractValidator<CepByAddressRequestDto>
{
    public CepByAddressRequestValidator()
    {
        RuleFor(x => x.Uf)
            .NotEmpty().WithMessage("UF é obrigatória.")
            .Length(2).WithMessage("UF deve ter 2 caracteres (ex: 'CE').");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("Cidade é obrigatória.")
            .MinimumLength(2).WithMessage("Cidade inválida.");

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Logradouro é obrigatório.")
            .MinimumLength(2).WithMessage("Logradouro inválido.");
    }
}
