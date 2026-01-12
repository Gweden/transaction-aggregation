using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using NSubstitute;
using TransactionAggregation.Application.Aggregation;
using TransactionAggregation.Application.Events;
using Xunit;

namespace TransactionAggregation.Aggregation.Tests;

public sealed class AggregationWorkerTests
{
    [Fact]
    public async Task RunOnceAsync_processes_unprocessed_events_in_batches()
    {
        var events = new List<TransactionEvent>
        {
            new(1, 100),
            new(2, 101),
            new(3, 102)
        };

        var eventStore = Substitute.For<ITransactionEventStore>();
        eventStore.GetUnprocessedAsync(Arg.Any<int>())
                  .Returns(events);

        var aggregator = Substitute.For<ITransactionAggregator>();

        var worker = new AggregationWorker(eventStore, aggregator);

        await worker.RunOnceAsync();

        await aggregator.Received(1)
        .AggregateAsync(Arg.Is<long[]>(ids => ids.SequenceEqual(events.Select(e => e.TransactionId))));

        await eventStore.Received(1).MarkProcessedAsync(Arg.Is<long[]>(ids => ids.SequenceEqual(events.Select(e => e.EventId))));
    }
}
