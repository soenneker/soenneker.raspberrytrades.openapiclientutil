using Soenneker.RaspberryTrades.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.RaspberryTrades.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IRaspberryTradesOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Gets the cached RaspberryTrades client.</summary>
    ValueTask<RaspberryTradesOpenApiClient> Get(CancellationToken cancellationToken = default);
}
