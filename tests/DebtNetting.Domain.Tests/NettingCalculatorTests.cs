using System;
using System.Linq;
using DebtNetting.Domain.Services;

namespace DebtNetting.Domain.Tests;

public sealed class NettingCalculatorTests
{
    private readonly NettingCalculator _calculator;

    public NettingCalculatorTests()
    {
        _calculator = new NettingCalculator();
    }

    [Fact]
    public void Calculate_NullClaims_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _calculator.Calculate(null!));
    }

    [Fact]
    public void Calculate_EmptyClaims_ReturnsEmptyPlan()
    {
        var plan = _calculator.Calculate([]);

        Assert.Empty(plan.Settlements);
        Assert.Empty(plan.Balances);
    }

    [Fact]
    public void Calculate_SingleClaim_ReturnsSingleSettlement()
    {
        var claims = new[]
        {
            new Claim("A", "B", 100m)
        };

        var plan = _calculator.Calculate(claims);

        Assert.Single(plan.Settlements);
        var settlement = plan.Settlements.First();
        Assert.Equal("A", settlement.FromCompany);
        Assert.Equal("B", settlement.ToCompany);
        Assert.Equal(100m, settlement.Amount);

        Assert.Equal(2, plan.Balances.Count);
    }

    [Fact]
    public void Calculate_BilateralNetting_SimplifiesClaims()
    {
        var claims = new[]
        {
            new Claim("A", "B", 100m),
            new Claim("B", "A", 40m)
        };

        var plan = _calculator.Calculate(claims);

        Assert.Single(plan.Settlements);
        var settlement = plan.Settlements.First();
        Assert.Equal("A", settlement.FromCompany);
        Assert.Equal("B", settlement.ToCompany);
        Assert.Equal(60m, settlement.Amount);
    }

    [Fact]
    public void Calculate_PerfectCircularClaims_ReturnsNoSettlements()
    {
        var claims = new[]
        {
            new Claim("A", "B", 100m),
            new Claim("B", "C", 100m),
            new Claim("C", "A", 100m)
        };

        var plan = _calculator.Calculate(claims);

        Assert.Empty(plan.Settlements);
        Assert.Empty(plan.Balances);
    }

    [Fact]
    public void Calculate_PartialCircularClaims_MinimizesSettlements()
    {
        var claims = new[]
        {
            new Claim("A", "B", 100m),
            new Claim("B", "C", 50m),
            new Claim("C", "A", 70m)
        };

        var plan = _calculator.Calculate(claims);

        Assert.NotEmpty(plan.Settlements);
        var totalSettled = plan.Settlements.Sum(s => s.Amount);
        Assert.Equal(50m, totalSettled);
    }

    [Fact]
    public void Calculate_MultipleDebtors_MatchesWithCreditors()
    {
        var claims = new[]
        {
            new Claim("A", "D", 100m),
            new Claim("B", "D", 50m),
            new Claim("C", "D", 30m)
        };

        var plan = _calculator.Calculate(claims);

        var totalToD = plan.Settlements
            .Where(s => s.ToCompany == "D")
            .Sum(s => s.Amount);

        Assert.Equal(180m, totalToD);
    }

    [Fact]
    public void Calculate_Balances_ReflectNetPositions()
    {
        var claims = new[]
        {
            new Claim("A", "B", 100m),
            new Claim("C", "B", 50m)
        };

        var plan = _calculator.Calculate(claims);

        var balanceA = plan.Balances.First(b => b.Company == "A");
        var balanceB = plan.Balances.First(b => b.Company == "B");
        var balanceC = plan.Balances.First(b => b.Company == "C");

        Assert.Equal(-100m, balanceA.Balance);
        Assert.Equal(150m, balanceB.Balance);
        Assert.Equal(-50m, balanceC.Balance);
    }

    [Fact]
    public void Calculate_CaseInsensitiveMatching_CombinesCorrectly()
    {
        var claims = new[]
        {
            new Claim("CompanyA", "CompanyB", 100m),
            new Claim("companyb", "COMPANYA", 60m)
        };

        var plan = _calculator.Calculate(claims);

        Assert.Single(plan.Settlements);
        Assert.Equal(40m, plan.Settlements.First().Amount);
    }

    [Fact]
    public void Calculate_ComplexScenario_ProducesCorrectBalances()
    {
        var claims = new[]
        {
            new Claim("A", "B", 100m),
            new Claim("A", "C", 50m),
            new Claim("B", "C", 30m),
            new Claim("C", "A", 80m)
        };

        var plan = _calculator.Calculate(claims);

        var balances = plan.Balances.ToDictionary(b => b.Company, b => b.Balance);

        balances.TryGetValue("A", out var netA);
        balances.TryGetValue("B", out var netB);
        balances.TryGetValue("C", out var netC);

        Assert.Equal(-70m, netA);
        Assert.Equal(70m, netB);
        Assert.Equal(0m, netC);
    }

    [Fact]
    public void Calculate_OnlyZeroBalances_ExcludesFromBalancesList()
    {
        var claims = new[]
        {
            new Claim("A", "B", 100m),
            new Claim("B", "A", 100m)
        };

        var plan = _calculator.Calculate(claims);

        Assert.Empty(plan.Balances);
        Assert.Empty(plan.Settlements);
    }
}
