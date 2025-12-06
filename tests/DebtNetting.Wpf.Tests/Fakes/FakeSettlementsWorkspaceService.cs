using System.Collections.Generic;
using DebtNetting.Application.DTO;
using DebtNetting.Wpf.Presentation.Services;

namespace DebtNetting.Wpf.Tests.Fakes;

public sealed class FakeSettlementsWorkspaceService : ISettlementsWorkspaceService
{
    private IReadOnlyCollection<SettlementDto>? _lastSavedSettlements;

    public int SaveSettlementsCallCount { get; private set; }

    public IReadOnlyCollection<SettlementDto>? LastSavedSettlements => _lastSavedSettlements;

    public void SaveSettlements(IReadOnlyCollection<SettlementDto> settlements)
    {
        SaveSettlementsCallCount++;
        _lastSavedSettlements = settlements;
    }

    public void Reset()
    {
        _lastSavedSettlements = null;
        SaveSettlementsCallCount = 0;
    }
}
