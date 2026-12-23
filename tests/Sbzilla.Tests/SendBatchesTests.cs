using Azure.Messaging.ServiceBus;
using Sbzilla.ServiceBus;

namespace Sbzilla.Tests;

public class SendBatchesTests
{
    /// <summary>Records each batch sent as the partition keys and session IDs of its messages.</summary>
    private sealed class RecordingSender : ServiceBusSender
    {
        private readonly Dictionary<ServiceBusMessageBatch, List<ServiceBusMessage>> _contents = [];

        public List<List<string>> Sent { get; } = [];

        public override ValueTask<ServiceBusMessageBatch> CreateMessageBatchAsync(CancellationToken cancellationToken = default)
        {
            var store = new List<ServiceBusMessage>();
            var batch = ServiceBusModelFactory.ServiceBusMessageBatch(1_000_000, store);
            _contents[batch] = store;
            return ValueTask.FromResult(batch);
        }

        public override Task SendMessagesAsync(ServiceBusMessageBatch messageBatch, CancellationToken cancellationToken = default)
        {
            var keys = _contents[messageBatch].Select(m => $"{m.SessionId}/{m.PartitionKey}").ToList();
            Sent.Add(keys);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task MessagesWithDifferentPartitionKeysOrSessionsGoInSeparateBatches()
    {
        var sender = new RecordingSender();
        ServiceBusMessage[] messages =
        [
            new("a") { PartitionKey = "5" },
            new("b") { PartitionKey = "7" },
            new("c") { PartitionKey = "5" },
            new("d") { SessionId = "s1" },
            new("e"),
        ];

        await ServiceBusOperations.SendBatchesAsync(sender, messages, CancellationToken.None);

        List<List<string>> expected = [["/5", "/5"], ["/7"], ["s1/"], ["/"]];
        Assert.Equal(expected, sender.Sent);
    }
}
