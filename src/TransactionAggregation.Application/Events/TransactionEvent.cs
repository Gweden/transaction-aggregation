namespace TransactionAggregation.Application.Events;

public sealed record TransactionEvent(
    long EventId,
    long TransactionId
);
