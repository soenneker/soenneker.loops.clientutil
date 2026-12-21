using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.Configuration;
using Soenneker.Extensions.ValueTask;
using Soenneker.Loops.Client.Abstract;
using Soenneker.Loops.ClientUtil.Abstract;
using Soenneker.Loops.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.Loops.ClientUtil;

/// <inheritdoc cref="ILoopsClientUtil" />
public sealed class LoopsClientUtil : ILoopsClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<LoopsOpenApiClient> _client;

    public LoopsClientUtil(ILoopsHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<LoopsOpenApiClient>(httpClientUtil, CreateClient);
    }

    private static async ValueTask<LoopsOpenApiClient> CreateClient(object state, CancellationToken token)
    {
        var httpClientUtil = (ILoopsHttpClient)state;
        HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

        var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

        return new LoopsOpenApiClient(requestAdapter);
    }

    public ValueTask<LoopsOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
