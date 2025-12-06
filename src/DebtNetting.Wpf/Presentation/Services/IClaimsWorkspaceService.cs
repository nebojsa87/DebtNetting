using System;
using System.Collections.Generic;
using DebtNetting.Application.DTO;

namespace DebtNetting.Wpf.Presentation.Services;

public class ClaimsLoadedEventArgs : EventArgs
{
    public IReadOnlyCollection<ClaimDto> Claims { get; }

    public ClaimsLoadedEventArgs(IReadOnlyCollection<ClaimDto> claims)
    {
        Claims = claims ?? throw new ArgumentNullException(nameof(claims));
    }
}

public interface IClaimsWorkspaceService
{
    void LoadClaims();
    void SaveClaims(IReadOnlyCollection<ClaimDto> claims);
    void SaveScenario(IReadOnlyCollection<ClaimDto> claims);
    event EventHandler<ClaimsLoadedEventArgs>? ClaimsLoaded;
}
