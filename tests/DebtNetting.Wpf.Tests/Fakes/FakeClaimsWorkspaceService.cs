using System;
using System.Collections.Generic;
using DebtNetting.Application.DTO;
using DebtNetting.Wpf.Presentation.Services;

namespace DebtNetting.Wpf.Tests.Fakes;

public sealed class FakeClaimsWorkspaceService : IClaimsWorkspaceService
{
    private IReadOnlyCollection<ClaimDto>? _claimsToLoad;
    private IReadOnlyCollection<ClaimDto>? _lastSavedClaims;
    private IReadOnlyCollection<ClaimDto>? _lastSavedScenario;
    private bool _shouldLoadClaims;

    public int LoadClaimsCallCount { get; private set; }
    public int SaveClaimsCallCount { get; private set; }
    public int SaveScenarioCallCount { get; private set; }

    public IReadOnlyCollection<ClaimDto>? LastSavedClaims => _lastSavedClaims;
    public IReadOnlyCollection<ClaimDto>? LastSavedScenario => _lastSavedScenario;

    public event EventHandler<ClaimsLoadedEventArgs>? ClaimsLoaded;

    public void SetClaimsToLoad(IReadOnlyCollection<ClaimDto> claims, bool shouldLoad = true)
    {
        _claimsToLoad = claims;
        _shouldLoadClaims = shouldLoad;
    }

    public void LoadClaims()
    {
        LoadClaimsCallCount++;

        if (_shouldLoadClaims && _claimsToLoad != null)
        {
            ClaimsLoaded?.Invoke(this, new ClaimsLoadedEventArgs(_claimsToLoad));
        }
    }

    public void SaveClaims(IReadOnlyCollection<ClaimDto> claims)
    {
        SaveClaimsCallCount++;
        _lastSavedClaims = claims;
    }

    public void SaveScenario(IReadOnlyCollection<ClaimDto> claims)
    {
        SaveScenarioCallCount++;
        _lastSavedScenario = claims;
    }

    public void Reset()
    {
        _claimsToLoad = null;
        _lastSavedClaims = null;
        _lastSavedScenario = null;
        _shouldLoadClaims = false;
        LoadClaimsCallCount = 0;
        SaveClaimsCallCount = 0;
        SaveScenarioCallCount = 0;
    }
}
