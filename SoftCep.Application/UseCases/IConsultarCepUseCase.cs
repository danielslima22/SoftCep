using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SoftCep.Application.DTOs;

namespace SoftCep.Application.UseCases
{
    public interface IConsultarCepUseCase
    {
        Task<CepResponseDto?> ExecuteByCepAsync(string cep, CancellationToken ct = default);
        Task<IEnumerable<CepResponseDto>> ExecuteByAddressAsync(string uf, string city, string street, CancellationToken ct = default);
    }
}
