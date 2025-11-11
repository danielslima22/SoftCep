using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Polly;

public class PolicyDelegatingHandler : DelegatingHandler
{
    private readonly IAsyncPolicy<HttpResponseMessage> _policy;

    public PolicyDelegatingHandler(IAsyncPolicy<HttpResponseMessage> policy)
    {
        _policy = policy ?? throw new ArgumentNullException(nameof(policy));
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        // Executa a requisição dentro da policy
        return _policy.ExecuteAsync((ct) => base.SendAsync(request, ct), cancellationToken);
    }
}
