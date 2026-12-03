using Mythetech.Framework.Desktop.Storage.LiteDb;
using Mythetech.Framework.Infrastructure.Queue;
using Shouldly;

namespace Mythetech.Framework.Test.Infrastructure.Queue;

public class QueueFactoryTests : IDisposable
{
    private readonly string _testDbPath = Path.Combine(Path.GetTempPath(), $"queue_factory_test_{Guid.NewGuid()}.db");

    [Fact(DisplayName = "A queue factory with only the sync member answers GetQueueNamesAsync from it")]
    public async Task SyncOnlyFactory_AnswersAsyncFromSync()
    {
        IQueueFactory factory = new SyncOnlyQueueFactory();

        var names = await factory.GetQueueNamesAsync();

        names.ShouldBe(["jobs", "mail"]);
    }

    [Fact(DisplayName = "The LiteDB factory lists a created queue asynchronously")]
    public async Task LiteDbFactory_ListsCreatedQueueAsync()
    {
        using var factory = new LiteDbQueueFactory(_testDbPath);
        var queue = factory.GetQueue<TestMessage>("jobs")!;
        await queue.EnqueueAsync(new TestMessage { Content = "Hello" });

        var names = await ((IQueueFactory)factory).GetQueueNamesAsync();

        names.ShouldContain("jobs");
    }

    public void Dispose()
    {
        if (File.Exists(_testDbPath))
            File.Delete(_testDbPath);
    }

    private sealed class SyncOnlyQueueFactory : IQueueFactory
    {
        public IQueue<T>? GetQueue<T>(string queueName) where T : class => null;

        public IEnumerable<string> GetQueueNames() => ["jobs", "mail"];

        public Task<bool> DeleteQueueAsync(string queueName) => Task.FromResult(false);
    }
}
