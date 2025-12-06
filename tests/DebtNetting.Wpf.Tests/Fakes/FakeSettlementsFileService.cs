using System.Collections.Generic;
using DebtNetting.Application.DTO;
using DebtNetting.Application.Infrastructure;

namespace DebtNetting.Wpf.Tests.Fakes;

public sealed class FakeSettlementsFileService : ISettlementsFileService
{
    private string? _lastSavedFilePath;
    private IReadOnlyCollection<SettlementDto>? _lastSavedSettlements;

    public string? LastSavedFilePath => _lastSavedFilePath;
    public IReadOnlyCollection<SettlementDto>? LastSavedSettlements => _lastSavedSettlements;

    public void SaveSettlements(string filePath, IReadOnlyCollection<SettlementDto> settlements)
    {
        _lastSavedFilePath = filePath;
        _lastSavedSettlements = settlements;
    }

    public void Reset()
    {
        _lastSavedFilePath = null;
        _lastSavedSettlements = null;
    }
}
