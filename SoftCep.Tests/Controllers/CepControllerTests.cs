using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using FluentAssertions;

namespace SoftCep.Tests.Controllers
{
    public class CepControllerTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public CepControllerTests(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task Deve_retornar_200_para_consulta_por_cep()
        {
            var response = await _client.GetAsync("/api/cep/60336232");
            response.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task Deve_retornar_400_para_endereco_invalido()
        {
            var response = await _client.GetAsync("/api/cep/search?uf=&city=&street=");
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }
    }
}
