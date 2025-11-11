namespace SoftCep.Infrastructure.ViaCep
{
    public interface IViaCepClient
    {
        Task<ViaCepResponse?> GetByCepAsync(string cep, CancellationToken ct = default);
        Task<IEnumerable<ViaCepResponse>> GetByAddressAsync(string uf, string city, string street, CancellationToken ct = default);
    }
}
