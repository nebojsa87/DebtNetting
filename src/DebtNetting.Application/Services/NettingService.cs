using System;
using System.Linq;
using DebtNetting.Application.DTO;
using DebtNetting.Domain;
using DebtNetting.Domain.Services;

namespace DebtNetting.Application.Services;

internal sealed class NettingService : INettingService
{
    private readonly INettingCalculator _calculator;

    public NettingService(INettingCalculator calculator)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
    }

    public NettingResult Calculate(NettingRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var domainClaims = request.Claims
            .Where(c =>
                !string.IsNullOrWhiteSpace(c.FromCompany) &&
                !string.IsNullOrWhiteSpace(c.ToCompany) &&
                !string.Equals(c.FromCompany, c.ToCompany, StringComparison.OrdinalIgnoreCase) &&
                c.Amount > 0)
            .Select(c => new Claim(
                c.FromCompany.Trim(),
                c.ToCompany.Trim(),
                c.Amount))
            .ToList();

        if (domainClaims.Count == 0)
        {
            return new NettingResult(
                settlements: [],
                balances: []);
        }

        var plan = _calculator.Calculate(domainClaims);

        var settlementsDto = plan.Settlements
            .Select(s => new SettlementDto
            {
                FromCompany = s.FromCompany,
                ToCompany = s.ToCompany,
                Amount = s.Amount
            })
            .ToList();

        var balancesDto = plan.Balances
            .Select(b => new CompanyBalanceDto
            {
                Company = b.Company,
                Balance = b.Balance
            })
            .ToList();

        return new NettingResult(settlementsDto, balancesDto);
    }
}
