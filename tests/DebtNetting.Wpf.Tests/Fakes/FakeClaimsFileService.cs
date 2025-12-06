using System.Collections.Generic;
using DebtNetting.Application.DTO;
using DebtNetting.Application.Infrastructure;

namespace DebtNetting.Wpf.Tests.Fakes;

public sealed class FakeClaimsFileService : IClaimsFileService
{
    private IReadOnlyCollection<ClaimDto>? _claimsToReturn;
    private string? _lastLoadedFilePath;
    private string? _lastSavedFilePath;
    private IReadOnlyCollection<ClaimDto>? _lastSavedClaims;

    public void SetClaimsToReturn(IReadOnlyCollection<ClaimDto> claims)
    {
        _claimsToReturn = claims;
    }

    public string? LastLoadedFilePath => _lastLoadedFilePath;
    public string? LastSavedFilePath => _lastSavedFilePath;
    public IReadOnlyCollection<ClaimDto>? LastSavedClaims => _lastSavedClaims;

    public IReadOnlyCollection<ClaimDto> LoadClaims(string filePath)
    {
        _lastLoadedFilePath = filePath;
        return _claimsToReturn ?? [];
    }

    public void SaveClaims(string filePath, IReadOnlyCollection<ClaimDto> claims)
    {
        _lastSavedFilePath = filePath;
        _lastSavedClaims = claims;
    }

    public void Reset()
    {
        _claimsToReturn = null;
        _lastLoadedFilePath = null;
        _lastSavedFilePath = null;
        _lastSavedClaims = null;
    }
}
