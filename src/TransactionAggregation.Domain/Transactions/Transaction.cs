namespace TransactionAggregation.Domain.Transactions;

public sealed class Transaction
{
    public long Id { get; }
    public Guid CustomerId { get; }
    public decimal Amount { get; }
    public DateTime OccurredAt { get; }
    public string Merchant { get; }
    public string? Category { get; private set; }

    public Transaction(
        long id,
        Guid customerId,
        decimal amount,
        DateTime occurredAt,
        string merchant)
    {
        if (string.IsNullOrWhiteSpace(merchant))
            throw new ArgumentException("Merchant is required", nameof(merchant));

        Id = id;
        CustomerId = customerId;
        Amount = amount;
        OccurredAt = occurredAt;
        Merchant = merchant;
    }

    public void AssignCategory(string category)
    {
        if (string.IsNullOrWhiteSpace(category))
            throw new ArgumentException("Category is required", nameof(category));

        Category = category;
    }
}
