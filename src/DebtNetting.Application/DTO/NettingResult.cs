using System;
using System.Collections.Generic;

namespace DebtNetting.Application.DTO;

public sealed class NettingResult
{
    public IReadOnlyCollection<SettlementDto> Settlements { get; }
    public IReadOnlyCollection<CompanyBalanceDto> Balances { get; }

    public NettingResult(
        IReadOnlyCollection<SettlementDto> settlements,
        IReadOnlyCollection<CompanyBalanceDto> balances)
    {
        Settlements = settlements ?? throw new ArgumentNullException(nameof(settlements));
        Balances = balances ?? [];
    }
}
