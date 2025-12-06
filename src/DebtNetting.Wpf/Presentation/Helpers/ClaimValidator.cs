using System;
using DebtNetting.Wpf.Presentation.Models;

namespace DebtNetting.Wpf.Presentation.Helpers;

internal static class ClaimValidator
{
    public static bool IsValidClaim(ClaimInputModel claim)
    {
        return !string.IsNullOrWhiteSpace(claim.FromCompany) &&
               !string.IsNullOrWhiteSpace(claim.ToCompany) &&
               !string.Equals(claim.FromCompany, claim.ToCompany, StringComparison.OrdinalIgnoreCase) &&
               claim.Amount > 0;
    }
}
