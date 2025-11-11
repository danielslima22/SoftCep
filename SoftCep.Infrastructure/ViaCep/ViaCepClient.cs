using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using Microsoft.Extensions.Http;

namespace SoftCep.Infrastructure.ViaCep
{
    public class ViaCepClient : IViaCepClient
    {
        private readonly IHttpClientFactory _httpFactory;
        private readonly ILogger<ViaCepClient> _logger;

        public ViaCepClient(IHttpClientFactory httpFactory, ILogger<ViaCepClient> logger)
        {
            _httpFactory = httpFactory ?? throw new ArgumentNullException(nameof(httpFactory));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<ViaCepResponse?> GetByCepAsync(string cep, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(cep))
            {
                _logger.LogWarning("Consulta ao ViaCEP ignorada: CEP vazio ou nulo.");
                return null;
            }

            var cleaned = new string(cep.Where(char.IsDigit).ToArray());
            if (cleaned.Length != 8)
            {
                _logger.LogWarning("Consulta ao ViaCEP ignorada: CEP inválido ({cep}).", cep);
                return null;
            }

            var client = _httpFactory.CreateClient("viacep");
            var endpoint = $"/ws/{cleaned}/json/";

            _logger.LogInformation("Consultando ViaCEP em {endpoint}", endpoint);

            HttpResponseMessage? res;
            try
            {
                res = await client.GetAsync(endpoint, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar ViaCEP para CEP {cep}", cleaned);
                return null;
            }

            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("ViaCEP retornou status {status} para CEP {cep}", res.StatusCode, cleaned);
                return null;
            }

            try
            {
                var model = await res.Content.ReadFromJsonAsync<ViaCepResponse>(cancellationToken: ct);
                if (model == null || model.Erro)
                {
                    _logger.LogWarning("ViaCEP não encontrou resultado para CEP {cep}", cleaned);
                    return null;
                }

                _logger.LogInformation("ViaCEP retornou dados válidos para CEP {cep}", cleaned);
                return model;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao desserializar resposta do ViaCEP para CEP {cep}", cleaned);
                return null;
            }
        }

        public async Task<IEnumerable<ViaCepResponse>> GetByAddressAsync(
            string uf,
            string city,
            string street,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(uf) ||
                string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(street))
            {
                _logger.LogWarning("Consulta ao ViaCEP ignorada: UF, cidade ou logradouro inválidos.");
                return Enumerable.Empty<ViaCepResponse>();
            }

            var client = _httpFactory.CreateClient("viacep");
            var endpoint = $"/ws/{uf}/{city}/{street}/json/";

            _logger.LogInformation("Consultando ViaCEP por endereço em {endpoint}", endpoint);

            HttpResponseMessage? res;
            try
            {
                res = await client.GetAsync(endpoint, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar ViaCEP por endereço {uf}/{city}/{street}", uf, city, street);
                return Enumerable.Empty<ViaCepResponse>();
            }

            if (!res.IsSuccessStatusCode)
            {
                _logger.LogWarning("ViaCEP retornou status {status} para {uf}/{city}/{street}",
                    res.StatusCode, uf, city, street);
                return Enumerable.Empty<ViaCepResponse>();
            }

            try
            {
                var models = await res.Content.ReadFromJsonAsync<List<ViaCepResponse>>(cancellationToken: ct);
                return models?.Where(m => !m.Erro) ?? Enumerable.Empty<ViaCepResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao desserializar resposta do ViaCEP para {uf}/{city}/{street}", uf, city, street);
                return Enumerable.Empty<ViaCepResponse>();
            }
        }
    }
}
