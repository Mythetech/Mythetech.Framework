using System.Threading.Channels;
using Mythetech.Framework.Desktop.Updates.Events;
using Mythetech.Framework.Infrastructure.MessageBus;

namespace Mythetech.Framework.Desktop.Updates;

/// <summary>
/// Carries download progress from Velopack's synchronous callback to the message bus, in the order it was reported.
/// </summary>
internal sealed class UpdateProgressRelay
{
    private readonly IMessageBus _messageBus;
    private readonly UpdateInfo _update;
    private readonly Channel<int> _progress = Channel.CreateUnbounded<int>(new UnboundedChannelOptions { SingleReader = true });
    private readonly Task _pump;

    public UpdateProgressRelay(IMessageBus messageBus, UpdateInfo update)
    {
        _messageBus = messageBus;
        _update = update;
        _pump = PumpAsync();
    }

    /// <summary>
    /// Queues a progress percentage. Reports after <see cref="CompleteAsync"/> are dropped.
    /// </summary>
    public void Report(int percent) => _progress.Writer.TryWrite(percent);

    /// <summary>
    /// Stops taking reports and returns once every queued report has been published.
    /// </summary>
    public async Task CompleteAsync()
    {
        _progress.Writer.TryComplete();
        await _pump;
    }

    private async Task PumpAsync()
    {
        await foreach (var percent in _progress.Reader.ReadAllAsync())
        {
            await _messageBus.PublishAsync(new UpdateDownloadProgress(_update, percent));
        }
    }
}
