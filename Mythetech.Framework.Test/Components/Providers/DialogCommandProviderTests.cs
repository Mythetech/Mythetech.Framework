using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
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

public class DialogCommandProviderTests : BunitContext
{
    private readonly InMemoryMessageBus _bus;

    public DialogCommandProviderTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
        _bus = new InMemoryMessageBus(Services, Substitute.For<ILogger<InMemoryMessageBus>>(), [], []);
        Services.AddSingleton<IMessageBus>(_bus);
    }

    [Fact(DisplayName = "Publishing ShowDialog returns once the dialog is shown, not when it closes")]
    public async Task ShowDialog_ReturnsOnceShown()
    {
        var host = Render<MudDialogProvider>();
        Render<DialogCommandProvider>();

        await _bus.PublishAsync(new ShowDialog(typeof(ProbeDialog), "Probe")).WaitAsync(TimeSpan.FromSeconds(5));

        host.WaitForAssertion(() => host.FindAll(".probe-dialog").Count.ShouldBe(1));
    }

    private sealed class ProbeDialog : ComponentBase
    {
        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(0, "div");
            builder.AddAttribute(1, "class", "probe-dialog");
            builder.AddContent(2, "Probe");
            builder.CloseElement();
        }
    }
}
