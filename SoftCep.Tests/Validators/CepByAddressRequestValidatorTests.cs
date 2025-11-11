using FluentValidation.TestHelper;
using SoftCep.Api.DTOs;
using SoftCep.Application.DTOs;
using SoftCep.Application.Validators;

namespace SoftCep.Tests.Validators
{
    public class CepByAddressRequestValidatorTests
    {
        private readonly CepByAddressRequestValidator _validator;

        public CepByAddressRequestValidatorTests()
        {
            _validator = new CepByAddressRequestValidator();
        }

        [Fact]
        public void Deve_validar_campos_obrigatorios()
        {
            var dto = new CepByAddressRequestDto();
            var result = _validator.TestValidate(dto);

            result.ShouldHaveValidationErrorFor(x => x.Uf);
            result.ShouldHaveValidationErrorFor(x => x.City);
            result.ShouldHaveValidationErrorFor(x => x.Street);
        }

        [Fact]
        public void Deve_passar_para_dados_validos()
        {
            var dto = new CepByAddressRequestDto
            {
                Uf = "CE",
                City = "Fortaleza",
                Street = "Rua Francisco Calaça"
            };

            var result = _validator.TestValidate(dto);
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
