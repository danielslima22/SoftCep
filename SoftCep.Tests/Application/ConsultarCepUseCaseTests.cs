using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using SoftCep.Application.DTOs;
using SoftCep.Application.UseCases;
using SoftCep.Infrastructure.Cache;
using SoftCep.Infrastructure.ViaCep;

namespace SoftCep.Tests.Application
{
    public class ConsultarCepUseCaseTests
    {
        private readonly Mock<IViaCepClient> _mockViaCep;
        private readonly Mock<ICacheService> _mockCache;
        private readonly Mock<ILogger<ConsultarCepUseCase>> _mockLogger;
        private readonly ConsultarCepUseCase _useCase;

        public ConsultarCepUseCaseTests()
        {
            _mockViaCep = new Mock<IViaCepClient>();
            _mockCache = new Mock<ICacheService>();
            _mockLogger = new Mock<ILogger<ConsultarCepUseCase>>();

            _useCase = new ConsultarCepUseCase(
                _mockViaCep.Object,
                _mockCache.Object,
                _mockLogger.Object
            );
        }

        [Fact]
        public async Task Deve_retornar_dados_quando_cep_valido()
        {
            // Arrange
            var cep = "60336232";
            var viaResponse = new ViaCepResponse
            {
                Cep = "60336-232",
                Uf = "CE",
                Localidade = "Fortaleza",
                Logradouro = "Rua José do Patrocínio"
            };

            // Simula cache vazio (TryGetValue retorna false)
            // Para métodos com out usamos It.Ref<T>.IsAny e Returns(false)
            _mockCache
                .Setup(x => x.TryGetValue(It.IsAny<string>(), out It.Ref<CepResponseDto>.IsAny))
                .Returns(false);

            // Simula resultado da consulta ao ViaCEP
            _mockViaCep
                .Setup(x => x.GetByCepAsync(cep, It.IsAny<CancellationToken>()))
                .ReturnsAsync(viaResponse);

            // Espera que o cache receba um CepResponseDto (não ViaCepResponse)
            _mockCache
                .Setup(x => x.Set(It.IsAny<string>(), It.IsAny<CepResponseDto>(), It.IsAny<TimeSpan>()));

            // Act
            var result = await _useCase.ExecuteByCepAsync(cep, default);

            // Assert
            result.Should().NotBeNull();
            result!.Uf.Should().Be("CE");

            _mockViaCep.Verify(x => x.GetByCepAsync(cep, It.IsAny<CancellationToken>()), Times.Once);

            // Verifica que foi gravado no cache com CepResponseDto
            _mockCache.Verify(x => x.Set(It.IsAny<string>(), It.IsAny<CepResponseDto>(), It.IsAny<TimeSpan>()), Times.Once);
        }

        [Fact]
        public async Task Deve_retornar_null_quando_cep_invalido()
        {
            // Arrange
            var cep = "00000000";

            _mockCache
                .Setup(x => x.TryGetValue(It.IsAny<string>(), out It.Ref<CepResponseDto>.IsAny))
                .Returns(false);

            _mockViaCep
                .Setup(x => x.GetByCepAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ViaCepResponse?)null);

            // Act
            var result = await _useCase.ExecuteByCepAsync(cep, default);

            // Assert
            result.Should().BeNull();
            _mockCache.Verify(x => x.Set(It.IsAny<string>(), It.IsAny<CepResponseDto>(), It.IsAny<TimeSpan>()), Times.Never);
        }
    }
}
