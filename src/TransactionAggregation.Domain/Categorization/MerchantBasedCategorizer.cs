using TransactionAggregation.Domain.Transactions;

namespace TransactionAggregation.Domain.Categorization;

public sealed class MerchantBasedCategorizer : ITransactionCategorizer
{
    public string Categorize(Transaction transaction)
    {
        if (transaction.Merchant.Contains("Woolworths", StringComparison.OrdinalIgnoreCase))
            return "Groceries";

        if (transaction.Merchant.Contains("Uber", StringComparison.OrdinalIgnoreCase))
            return "Transport";

        return "Uncategorized";
    }
}
