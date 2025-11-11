namespace SoftCep.Infrastructure.Persistence
{
    public interface ISoftDbCloudRepository
    {
        Task SaveConsultaLogAsync(string info, CancellationToken ct = default);
    }
}
