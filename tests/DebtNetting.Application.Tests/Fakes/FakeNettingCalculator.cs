using System.Collections.Generic;
using DebtNetting.Domain;
using DebtNetting.Domain.Services;

namespace DebtNetting.Application.Tests.Fakes;

public sealed class FakeNettingCalculator : INettingCalculator
{
    private NettingPlan? _planToReturn;
    private IReadOnlyCollection<Claim>? _lastCalculatedClaims;
    private int _calculateCallCount;

    public void SetPlanToReturn(NettingPlan plan)
    {
        _planToReturn = plan;
    }

    public IReadOnlyCollection<Claim>? LastCalculatedClaims => _lastCalculatedClaims;

    public int CalculateCallCount => _calculateCallCount;

    public NettingPlan Calculate(IReadOnlyCollection<Claim> claims)
    {
        _calculateCallCount++;
        _lastCalculatedClaims = claims;

        if (_planToReturn != null)
        {
            return _planToReturn;
        }

        return new NettingPlan(
            settlements: [],
            balances: []);
    }

    public void Reset()
    {
        _planToReturn = null;
        _lastCalculatedClaims = null;
        _calculateCallCount = 0;
    }
}
