using System.Collections.Generic;

namespace DebtNetting.Domain.Services;

public interface INettingCalculator
{
    NettingPlan Calculate(IReadOnlyCollection<Claim> claims);
}
