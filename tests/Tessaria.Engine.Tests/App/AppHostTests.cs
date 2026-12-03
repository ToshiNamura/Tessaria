using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Tessaria.Engine.App;
using Tessaria.Engine.Logging;
using Xunit;

namespace Tessaria.Engine.Tests.App;

public sealed class AppHostTests
{
    [Fact]
    public void Create_ResolvesGameLogger_FromServices()
    {
        using IHost host = AppHost.Create([]);

        GameLogger logger = host.Services.GetRequiredService<GameLogger>();

        Assert.NotNull(logger);
    }

    [Fact]
    public void Create_EnvironmentVariable_OverridesConfiguration()
    {
        const string environmentName = "Tessaria__Test__AppHostOverride";
        Environment.SetEnvironmentVariable(environmentName, "env-value");
        try
        {
            using IHost host = AppHost.Create([]);
            IConfiguration configuration = host.Services.GetRequiredService<IConfiguration>();

            Assert.Equal("env-value", configuration["Tessaria:Test:AppHostOverride"]);
        }
        finally
        {
            Environment.SetEnvironmentVariable(environmentName, null);
        }
    }

    [Fact]
    public void Create_CustomService_IsRegistered()
    {
        using IHost host = AppHost.Create(
            [], builder => builder.Services.AddSingleton("marker"));

        string marker = host.Services.GetRequiredService<string>();

        Assert.Equal("marker", marker);
    }
}
