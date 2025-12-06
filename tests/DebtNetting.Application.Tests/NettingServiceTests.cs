using System;
using System.Collections.Generic;
using System.Linq;
using DebtNetting.Application.DTO;
using DebtNetting.Application.Services;
using DebtNetting.Domain.Services;

namespace DebtNetting.Application.Tests;

public sealed class NettingServiceTests
{
    private readonly NettingService _service;

    public NettingServiceTests()
    {
        _service = new NettingService(new NettingCalculator());
    }

    [Fact]
    public void Calculate_NullRequest_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _service.Calculate(null!));
    }

    [Fact]
    public void Calculate_EmptyClaims_ReturnsEmptySettlements()
    {
        var request = new NettingRequest([]);
        var result = _service.Calculate(request);

        Assert.Empty(result.Settlements);
    }

    [Fact]
    public void Calculate_SingleValidClaim_ReturnsSingleSettlement()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Single(result.Settlements);
        var settlement = result.Settlements.First();
        Assert.Equal("A", settlement.FromCompany);
        Assert.Equal("B", settlement.ToCompany);
        Assert.Equal(100m, settlement.Amount);
    }

    [Fact]
    public void Calculate_BilateralNetting_SimplifiesClaims()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100m },
            new ClaimDto { FromCompany = "B", ToCompany = "A", Amount = 40m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Single(result.Settlements);
        var settlement = result.Settlements.First();
        Assert.Equal("A", settlement.FromCompany);
        Assert.Equal("B", settlement.ToCompany);
        Assert.Equal(60m, settlement.Amount);
    }

    [Fact]
    public void Calculate_CircularClaims_OptimizesSettlements()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100m },
            new ClaimDto { FromCompany = "B", ToCompany = "C", Amount = 100m },
            new ClaimDto { FromCompany = "C", ToCompany = "A", Amount = 100m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Empty(result.Settlements);
    }

    [Fact]
    public void Calculate_PartialCircularClaims_ReturnsMinimalSettlements()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100m },
            new ClaimDto { FromCompany = "B", ToCompany = "C", Amount = 50m },
            new ClaimDto { FromCompany = "C", ToCompany = "A", Amount = 70m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.NotEmpty(result.Settlements);
        var totalSettled = result.Settlements.Sum(s => s.Amount);
        Assert.Equal(50m, totalSettled);
    }

    [Fact]
    public void Calculate_ComplexMultipleCompanies_ReturnsCorrectSettlements()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100m },
            new ClaimDto { FromCompany = "A", ToCompany = "C", Amount = 50m },
            new ClaimDto { FromCompany = "B", ToCompany = "C", Amount = 30m },
            new ClaimDto { FromCompany = "C", ToCompany = "A", Amount = 80m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.NotEmpty(result.Settlements);

        var totalIn = new Dictionary<string, decimal>();
        var totalOut = new Dictionary<string, decimal>();

        foreach (var settlement in result.Settlements)
        {
            if (!totalOut.ContainsKey(settlement.FromCompany))
                totalOut[settlement.FromCompany] = 0;
            totalOut[settlement.FromCompany] += settlement.Amount;

            if (!totalIn.ContainsKey(settlement.ToCompany))
                totalIn[settlement.ToCompany] = 0;
            totalIn[settlement.ToCompany] += settlement.Amount;
        }

        var netA = (totalIn.GetValueOrDefault("A") - totalOut.GetValueOrDefault("A"));
        var netB = (totalIn.GetValueOrDefault("B") - totalOut.GetValueOrDefault("B"));
        var netC = (totalIn.GetValueOrDefault("C") - totalOut.GetValueOrDefault("C"));

        Assert.Equal(-70m, netA);
        Assert.Equal(70m, netB);
        Assert.Equal(0m, netC);
    }

    [Fact]
    public void Calculate_IgnoresInvalidClaims_WithNullOrWhitespaceCompanyNames()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "", ToCompany = "B", Amount = 100m },
            new ClaimDto { FromCompany = "A", ToCompany = "   ", Amount = 100m },
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 50m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Single(result.Settlements);
        Assert.Equal(50m, result.Settlements.First().Amount);
    }

    [Fact]
    public void Calculate_IgnoresInvalidClaims_WithSameFromAndToCompany()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "A", Amount = 100m },
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 50m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Single(result.Settlements);
        Assert.Equal("B", result.Settlements.First().ToCompany);
    }

    [Fact]
    public void Calculate_IgnoresInvalidClaims_WithZeroOrNegativeAmount()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 0m },
            new ClaimDto { FromCompany = "A", ToCompany = "C", Amount = -50m },
            new ClaimDto { FromCompany = "A", ToCompany = "D", Amount = 100m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Single(result.Settlements);
        Assert.Equal("D", result.Settlements.First().ToCompany);
    }

    [Fact]
    public void Calculate_CaseInsensitiveCompanyNames_TreatsAsSameCompany()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "CompanyA", ToCompany = "CompanyB", Amount = 100m },
            new ClaimDto { FromCompany = "companyb", ToCompany = "COMPANYA", Amount = 60m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Single(result.Settlements);
        Assert.Equal(40m, result.Settlements.First().Amount);
    }

    [Fact]
    public void Calculate_TrimsWhitespace_FromCompanyNames()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "  A  ", ToCompany = "  B  ", Amount = 100m },
            new ClaimDto { FromCompany = "B", ToCompany = "A", Amount = 40m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Single(result.Settlements);
        var settlement = result.Settlements.First();
        Assert.Equal("A", settlement.FromCompany);
        Assert.Equal("B", settlement.ToCompany);
        Assert.Equal(60m, settlement.Amount);
    }

    [Fact]
    public void Calculate_AllInvalidClaims_ReturnsEmptySettlements()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "", ToCompany = "B", Amount = 100m },
            new ClaimDto { FromCompany = "A", ToCompany = "A", Amount = 100m },
            new ClaimDto { FromCompany = "C", ToCompany = "D", Amount = 0m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Empty(result.Settlements);
    }

    [Fact]
    public void Calculate_MultipleDebtorsAndCreditors_BalancesCorrectly()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "D", Amount = 100m },
            new ClaimDto { FromCompany = "B", ToCompany = "D", Amount = 50m },
            new ClaimDto { FromCompany = "C", ToCompany = "D", Amount = 30m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        var totalToD = result.Settlements
            .Where(s => s.ToCompany.Equals("D", StringComparison.OrdinalIgnoreCase))
            .Sum(s => s.Amount);

        Assert.Equal(180m, totalToD);
    }
}
