using TransactionAggregation.Domain.Transactions;

namespace TransactionAggregation.Domain.Categorization;

public interface ITransactionCategorizer
{
    string Categorize(Transaction transaction);
}
