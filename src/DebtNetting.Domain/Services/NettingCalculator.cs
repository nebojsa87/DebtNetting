using System;
using System.Collections.Generic;
using System.Linq;

namespace DebtNetting.Domain.Services;

internal sealed class NettingCalculator : INettingCalculator
{
    public NettingPlan Calculate(IReadOnlyCollection<Claim> claims)
    {
        ArgumentNullException.ThrowIfNull(claims);

        if (claims.Count == 0)
        {
            return new NettingPlan(
                settlements: [],
                balances: []);
        }

        var preparedClaims = PrepareClaims(claims);
        var simplifiedClaims = PerformBilateralNetting(preparedClaims);
        var balancesByCompany = CalculateCompanyBalances(simplifiedClaims);

        return CreateNettingPlan(balancesByCompany);
    }

    private static List<(string From, string To, decimal Amount)> PrepareClaims(IReadOnlyCollection<Claim> claims)
    {
        return claims
            .Select(c => (
                From: c.FromCompany,
                To: c.ToCompany,
                c.Amount))
            .ToList();
    }

    private static List<(string From, string To, decimal Amount)> PerformBilateralNetting(
        List<(string From, string To, decimal Amount)> preparedClaims)
    {
        var pairNet = new Dictionary<(string A, string B), decimal>();

        foreach (var (From, To, Amount) in preparedClaims)
        {
            var key = string.CompareOrdinal(From, To) < 0
                ? (From, To)
                : (To, From);

            if (!pairNet.TryGetValue(key, out var current))
                current = 0m;

            if (key == (From, To))
                current += Amount;
            else
                current -= Amount;

            pairNet[key] = current;
        }

        var simplifiedClaims = new List<(string From, string To, decimal Amount)>();

        foreach (var kvp in pairNet)
        {
            var (a, b) = kvp.Key;
            var value = kvp.Value;

            if (value > 0)
                simplifiedClaims.Add((a, b, value));
            else if (value < 0)
                simplifiedClaims.Add((b, a, -value));
        }

        return simplifiedClaims;
    }

    private static Dictionary<string, decimal> CalculateCompanyBalances(
        List<(string From, string To, decimal Amount)> simplifiedClaims)
    {
        var balance = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        void AddBalance(string company, decimal delta)
        {
            if (!balance.TryGetValue(company, out var cur))
                cur = 0m;
            balance[company] = cur + delta;
        }

        foreach (var (From, To, Amount) in simplifiedClaims)
        {
            AddBalance(From, -Amount);
            AddBalance(To, Amount);
        }

        return balance;
    }

    private static NettingPlan CreateNettingPlan(Dictionary<string, decimal> balance)
    {
        var debtors = new Queue<(string Company, decimal Amount)>();
        var creditors = new Queue<(string Company, decimal Amount)>();

        foreach (var kvp in balance)
        {
            if (kvp.Value < 0)
                debtors.Enqueue((kvp.Key, -kvp.Value));
            else if (kvp.Value > 0)
                creditors.Enqueue((kvp.Key, kvp.Value));
        }

        var balances = balance
            .Where(kv => kv.Value != 0)
            .Select(kv => new CompanyBalance(kv.Key, kv.Value))
            .ToList();

        var settlements = new List<Settlement>();

        while (debtors.Count > 0 && creditors.Count > 0)
        {
            var (debtor, dAmount) = debtors.Dequeue();
            var (creditor, cAmount) = creditors.Dequeue();

            var payment = Math.Min(dAmount, cAmount);

            settlements.Add(new Settlement(debtor, creditor, payment));

            var remainingDebt = dAmount - payment;
            var remainingCredit = cAmount - payment;

            if (remainingDebt > 0)
                debtors.Enqueue((debtor, remainingDebt));

            if (remainingCredit > 0)
                creditors.Enqueue((creditor, remainingCredit));
        }

        return new NettingPlan(settlements, balances);
    }
}
