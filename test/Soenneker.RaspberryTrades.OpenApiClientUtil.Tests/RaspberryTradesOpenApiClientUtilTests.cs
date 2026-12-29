using System.Threading.Tasks;
using Soenneker.RaspberryTrades.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.RaspberryTrades.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class RaspberryTradesOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IRaspberryTradesOpenApiClientUtil _openapiclientutil;

    public RaspberryTradesOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IRaspberryTradesOpenApiClientUtil>(true);
    }

    [Test]
    public async Task UsesConfiguredBaseUrl()
    {
        var client = await _openapiclientutil.Get();
        var request = client.Api.V1.Guidance["AAPL"].ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://example.invalid/proxy/api/v1/guidance/AAPL");
        await Assert.That(ReferenceEquals(client, await _openapiclientutil.Get())).IsTrue();
    }
}
