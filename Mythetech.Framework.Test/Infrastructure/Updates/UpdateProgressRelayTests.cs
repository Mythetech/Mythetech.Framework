using System.Collections.Concurrent;
using Mythetech.Framework.Desktop.Updates;
using Mythetech.Framework.Desktop.Updates.Events;
using Mythetech.Framework.Infrastructure.MessageBus;
using NSubstitute;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.Updates;

public class UpdateProgressRelayTests
{
    private readonly ConcurrentQueue<int> _published = new();
    private readonly IMessageBus _bus = Substitute.For<IMessageBus>();
    private readonly UpdateInfo _update = new() { TargetVersion = new Version(2, 0, 0) };

    public UpdateProgressRelayTests()
    {
        _bus.PublishAsync(Arg.Any<UpdateDownloadProgress>())
            .Returns(Task.CompletedTask)
            .AndDoes(call => _published.Enqueue(call.Arg<UpdateDownloadProgress>().Progress));
    }

    [Fact(DisplayName = "Download progress reaches the bus in order before the relay completes")]
    public async Task Progress_IsPublishedInOrder_BeforeCompletion()
    {
        var relay = new UpdateProgressRelay(_bus, _update);

        relay.Report(10);
        relay.Report(40);
        relay.Report(100);
        await relay.CompleteAsync();

        _published.ToArray().ShouldBe([10, 40, 100]);
    }

    [Fact(DisplayName = "A progress report after completion is dropped")]
    public async Task LateReport_IsDropped()
    {
        var relay = new UpdateProgressRelay(_bus, _update);
        relay.Report(50);
        await relay.CompleteAsync();

        Should.NotThrow(() => relay.Report(100));

        _published.ToArray().ShouldBe([50]);
    }
}
