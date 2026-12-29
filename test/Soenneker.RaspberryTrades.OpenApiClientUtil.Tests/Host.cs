using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Soenneker.TestHosts.Unit;
using Soenneker.Utils.Test;
using Soenneker.RaspberryTrades.OpenApiClientUtil.Registrars;

namespace Soenneker.RaspberryTrades.OpenApiClientUtil.Tests;

public sealed class Host : UnitTestHost
{
    public override Task InitializeAsync()
    {
        SetupIoC(Services);

        return base.InitializeAsync();
    }

    private static void SetupIoC(IServiceCollection services)
    {
        services.AddLogging(builder =>
        {
            builder.AddSerilog(dispose: false);
        });

        IConfiguration config = TestUtil.BuildConfig();
        config["RaspberryTrades:ApiKey"] = "unit-test-key";
        config["RaspberryTrades:ClientBaseUrl"] = "https://example.invalid/proxy/";
        services.AddSingleton(config);

        services.AddRaspberryTradesOpenApiClientUtilAsScoped();
    }
}
