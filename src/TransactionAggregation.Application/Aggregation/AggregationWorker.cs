using TransactionAggregation.Application.Events;

namespace TransactionAggregation.Application.Aggregation;

public sealed class AggregationWorker
{
    private readonly ITransactionEventStore _eventStore;
    private readonly ITransactionAggregator _aggregator;

    public AggregationWorker(
        ITransactionEventStore eventStore,
        ITransactionAggregator aggregator)
    {
        _eventStore = eventStore;
        _aggregator = aggregator;
    }

    public async Task RunOnceAsync()
    {
        var events = await _eventStore.GetUnprocessedAsync(batchSize: 1000);

        if (!events.Any())
            return;

        var transactionIds = events
            .Select(e => e.TransactionId)
            .ToArray();

        await _aggregator.AggregateAsync(transactionIds);

        await _eventStore.MarkProcessedAsync(
            events.Select(e => e.EventId).ToArray());
    }
}
