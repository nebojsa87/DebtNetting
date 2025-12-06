using System;

namespace DebtNetting.Domain;

public sealed class Settlement
{
    public string FromCompany { get; }
    public string ToCompany { get; }
    public decimal Amount { get; }

    public Settlement(string fromCompany, string toCompany, decimal amount)
    {
        if (string.IsNullOrWhiteSpace(fromCompany))
            throw new ArgumentException("From company must be provided.", nameof(fromCompany));

        if (string.IsNullOrWhiteSpace(toCompany))
            throw new ArgumentException("To company must be provided.", nameof(toCompany));

        if (string.Equals(fromCompany, toCompany, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("From and To companies cannot be the same.");

        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");

        FromCompany = fromCompany.Trim();
        ToCompany = toCompany.Trim();
        Amount = amount;
    }

    public override string ToString()
        => $"{FromCompany} -> {ToCompany}: {Amount}";
}
