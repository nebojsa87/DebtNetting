using System.Collections.Generic;
using DebtNetting.Application.DTO;

namespace DebtNetting.Application.Infrastructure;

public interface IClaimsFileService
{
    IReadOnlyCollection<ClaimDto> LoadClaims(string filePath);
    void SaveClaims(string filePath, IReadOnlyCollection<ClaimDto> claims);
}
