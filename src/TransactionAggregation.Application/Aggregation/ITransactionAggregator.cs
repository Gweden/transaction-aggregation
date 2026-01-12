namespace TransactionAggregation.Application.Aggregation;

public interface ITransactionAggregator
{
    Task AggregateAsync(long[] transactionIds);
}
