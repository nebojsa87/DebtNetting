using System;
using System.Collections.Generic;

namespace DebtNetting.Domain;

public sealed class NettingPlan
{
    public IReadOnlyCollection<Settlement> Settlements { get; }
    public IReadOnlyCollection<CompanyBalance> Balances { get; }

    public NettingPlan(
        IReadOnlyCollection<Settlement> settlements,
        IReadOnlyCollection<CompanyBalance> balances)
    {
        Settlements = settlements ?? throw new ArgumentNullException(nameof(settlements));
        Balances = balances ?? throw new ArgumentNullException(nameof(balances));
    }
}
