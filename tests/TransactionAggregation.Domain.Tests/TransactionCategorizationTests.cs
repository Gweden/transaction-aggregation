using System;
using FluentAssertions;
using TransactionAggregation.Domain.Categorization;
using TransactionAggregation.Domain.Transactions;
using Xunit;

namespace TransactionAggregation.Domain.Tests;

public sealed class TransactionCategorizationTests
{
    [Fact]
    public void Categorize_assigns_expected_category_based_on_merchant()
    {
        var transaction = new Transaction(
            id: 1,
            customerId: Guid.NewGuid(),
            amount: -250.00m,
            occurredAt: DateTime.UtcNow,
            merchant: "Woolworths"
        );

        ITransactionCategorizer categorizer = new MerchantBasedCategorizer();

        var category = categorizer.Categorize(transaction);
        transaction.AssignCategory(category);

        transaction.Category.Should().Be("Groceries");
    }
}
