namespace TransactionAggregation.Application.Events;

public interface ITransactionEventStore
{
    Task<IReadOnlyCollection<TransactionEvent>> GetUnprocessedAsync(int batchSize);
    Task MarkProcessedAsync(long[] eventIds);
}
