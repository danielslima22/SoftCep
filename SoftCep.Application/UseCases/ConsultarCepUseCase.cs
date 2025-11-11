using Microsoft.Extensions.Logging;
using SoftCep.Application.DTOs;
using SoftCep.Infrastructure.Cache;
using SoftCep.Infrastructure.ViaCep;

namespace SoftCep.Application.UseCases
{
    public class ConsultarCepUseCase : IConsultarCepUseCase
    {
        private readonly IViaCepClient _viaCep;
        private readonly ICacheService _cache;
        private readonly ILogger<ConsultarCepUseCase> _logger;

        public ConsultarCepUseCase(IViaCepClient viaCep, ICacheService cache, ILogger<ConsultarCepUseCase> logger)
        {
            _viaCep = viaCep;
            _cache = cache;
            _logger = logger;
        }

        public async Task<CepResponseDto?> ExecuteByCepAsync(string cep, CancellationToken ct = default)
        {
            var key = $"cep:{cep}";
            if (_cache.TryGetValue<CepResponseDto>(key, out var cached))
            {
                return cached;
            }

            var via = await _viaCep.GetByCepAsync(cep, ct);
            if (via == null) return null;

            var dto = new CepResponseDto
            {
                Cep = via.Cep,
                Logradouro = via.Logradouro,
                Complemento = via.Complemento,
                Bairro = via.Bairro,
                Localidade = via.Localidade,
                Uf = via.Uf,
                Ibge = via.Ibge,
                Gia = via.Gia,
                Ddd = via.Ddd,
                Siafi = via.Siafi
            };

            _cache.Set(key, dto, TimeSpan.FromDays(1));
            return dto;
        }

        public async Task<IEnumerable<CepResponseDto>> ExecuteByAddressAsync(string uf, string city, string street, CancellationToken ct = default)
        {
            var viaList = await _viaCep.GetByAddressAsync(uf, city, street, ct);
            return viaList.Select(v => new CepResponseDto
            {
                Cep = v.Cep,
                Logradouro = v.Logradouro,
                Bairro = v.Bairro,
                Localidade = v.Localidade,
                Uf = v.Uf
            });
        }
    }
}
