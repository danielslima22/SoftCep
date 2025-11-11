using Microsoft.AspNetCore.Mvc;
using SoftCep.Application.DTOs;
using SoftCep.Application.UseCases;

namespace SoftCep.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CepController : ControllerBase
    {
        private readonly IConsultarCepUseCase _useCase;

        public CepController(IConsultarCepUseCase useCase)
        {
            _useCase = useCase;
        }

        // GET api/cep/01001000
        [HttpGet("{cep}")]
        public async Task<IActionResult> GetByCep(string cep, CancellationToken ct)
        {
            var result = await _useCase.ExecuteByCepAsync(cep, ct);
            if (result == null) return NotFound();
            return Ok(result);
        }

        // GET api/cep?uf=SP&city=Sao Paulo&street=Avenida
        [HttpGet("search")]
        public async Task<IActionResult> GetByAddress([FromQuery] CepByAddressRequestDto request, CancellationToken ct)
        {
            if (request == null) return BadRequest();

            // opcional: normalizar inputs
            var uf = request.Uf?.Trim().ToUpperInvariant() ?? string.Empty;
            var city = request.City?.Trim() ?? string.Empty;
            var street = request.Street?.Trim() ?? string.Empty;

            var results = await _useCase.ExecuteByAddressAsync(uf, city, street, ct);
            return Ok(results);
        }
    }
}

