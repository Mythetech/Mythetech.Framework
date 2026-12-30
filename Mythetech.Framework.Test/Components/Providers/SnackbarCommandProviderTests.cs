using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MudBlazor;
using MudBlazor.Services;
using Mythetech.Framework.Desktop.Components.Providers;
using Mythetech.Framework.Infrastructure.Commands;
using Mythetech.Framework.Infrastructure.MessageBus;
using NSubstitute;
using Shouldly;

namespace Mythetech.Framework.Test.Components.Providers;

public class SnackbarCommandProviderTests : BunitContext
{
    private readonly InMemoryMessageBus _bus;

    public SnackbarCommandProviderTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
        _bus = new InMemoryMessageBus(Services, Substitute.For<ILogger<InMemoryMessageBus>>(), [], []);
        Services.AddSingleton<IMessageBus>(_bus);
        Render<SnackbarCommandProvider>();
    }

    [Fact(DisplayName = "Publishing AddNotification shows a snackbar with its severity")]
    public async Task AddNotification_ShowsSnackbar()
    {
        await _bus.PublishAsync(new AddNotification("Saved", Severity.Success));

        ShownSeverity().ShouldBe(Severity.Success);
    }

    [Theory(DisplayName = "Publishing ShowNotification shows a snackbar with the matching severity")]
    [InlineData(NotificationSeverity.Normal, Severity.Normal)]
    [InlineData(NotificationSeverity.Info, Severity.Info)]
    [InlineData(NotificationSeverity.Success, Severity.Success)]
    [InlineData(NotificationSeverity.Warning, Severity.Warning)]
    [InlineData(NotificationSeverity.Error, Severity.Error)]
    public async Task ShowNotification_ShowsSnackbar(NotificationSeverity severity, Severity expected)
    {
        await _bus.PublishAsync(new ShowNotification("Saved", severity));

        ShownSeverity().ShouldBe(expected);
    }

    private Severity ShownSeverity()
        => Services.GetRequiredService<ISnackbar>().ShownSnackbars.ShouldHaveSingleItem().Severity;
}
