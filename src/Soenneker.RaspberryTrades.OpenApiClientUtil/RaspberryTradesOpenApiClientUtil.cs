using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.RaspberryTrades.HttpClients.Abstract;
using Soenneker.RaspberryTrades.OpenApiClientUtil.Abstract;
using Soenneker.RaspberryTrades.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.RaspberryTrades.OpenApiClientUtil;

public sealed class RaspberryTradesOpenApiClientUtil : IRaspberryTradesOpenApiClientUtil
{
    private readonly AsyncSingleton<RaspberryTradesOpenApiClient> _client;

    public RaspberryTradesOpenApiClientUtil(IRaspberryTradesOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<RaspberryTradesOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new RaspberryTradesOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<RaspberryTradesOpenApiClient> Get(CancellationToken cancellationToken = default)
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
