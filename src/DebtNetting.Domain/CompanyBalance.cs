using System;

namespace DebtNetting.Domain;

public sealed class CompanyBalance
{
    public string Company { get; }
    public decimal Balance { get; }

    public CompanyBalance(string company, decimal balance)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(company);

        Company = company;
        Balance = balance;
    }

    public bool IsCreditor => Balance > 0;
    public bool IsDebtor => Balance < 0;
}
