using System;
using System.Collections.Generic;

namespace DebtNetting.Application.DTO;

public sealed class NettingRequest
{
    public IReadOnlyCollection<ClaimDto> Claims { get; }

    public NettingRequest(IReadOnlyCollection<ClaimDto> claims)
    {
        Claims = claims ?? throw new ArgumentNullException(nameof(claims));
    }
}
