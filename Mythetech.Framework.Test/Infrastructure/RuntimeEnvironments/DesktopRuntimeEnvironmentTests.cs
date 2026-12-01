using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Mythetech.Framework.Desktop;
using Mythetech.Framework.Infrastructure.Environment;
using Mythetech.Framework.Infrastructure.Plugins;
using NSubstitute;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.RuntimeEnvironments;

public class DesktopRuntimeEnvironmentTests
{
    [Theory(DisplayName = "The runtime environment takes its name from the host")]
    [InlineData("Development")]
    [InlineData("Production")]
    [InlineData("Staging")]
    public void RuntimeEnvironment_TakesNameFromHost(string name)
    {
        var runtime = Resolve(Host(name));

        runtime.Name.ShouldBe(name);
        runtime.IsDevelopment().ShouldBe(name == "Development");
    }

    [Fact(DisplayName = "The runtime environment from the host keeps the version and base address given")]
    public void RuntimeEnvironment_KeepsVersionAndBaseAddress()
    {
        var runtime = Resolve(Host("Production"), new Version(2, 3, 4), "app://horizon");

        runtime.Version.ShouldBe(new Version(2, 3, 4));
        runtime.BaseAddress.ShouldBe("app://horizon");
        runtime.Platform.ShouldBe(Platform.Desktop);
    }

    private static IHostEnvironment Host(string name)
    {
        var host = Substitute.For<IHostEnvironment>();
        host.EnvironmentName.Returns(name);
        return host;
    }

    private static IRuntimeEnvironment Resolve(IHostEnvironment host, Version? version = null, string baseAddress = "app://")
    {
        var services = new ServiceCollection();
        services.AddRuntimeEnvironment(host, version, baseAddress);
        return services.BuildServiceProvider().GetRequiredService<IRuntimeEnvironment>();
    }
}
