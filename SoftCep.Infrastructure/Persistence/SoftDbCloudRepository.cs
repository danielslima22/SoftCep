using Microsoft.Extensions.Logging;
using System.Threading;
using System.Threading.Tasks;

namespace SoftCep.Infrastructure.Persistence
{
    public class SoftDbCloudRepository : ISoftDbCloudRepository
    {
        private readonly ILogger<SoftDbCloudRepository> _logger;
        public SoftDbCloudRepository(ILogger<SoftDbCloudRepository> logger) => _logger = logger;

        public Task SaveConsultaLogAsync(string info, CancellationToken ct = default)
        {
            _logger.LogInformation("SoftDBCloud placeholder - {info}", info);
            return Task.CompletedTask;
        }
    }
}
