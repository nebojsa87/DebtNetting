using System;
using System.Linq;
using DebtNetting.Application.DTO;
using DebtNetting.Application.Services;
using DebtNetting.Application.Tests.Fakes;
using DebtNetting.Domain;

namespace DebtNetting.Application.Tests;

public sealed class NettingServiceUnitTests
{
    private readonly FakeNettingCalculator _fakeCalculator;
    private readonly NettingService _service;

    public NettingServiceUnitTests()
    {
        _fakeCalculator = new FakeNettingCalculator();
        _service = new NettingService(_fakeCalculator);
    }

    [Fact]
    public void Constructor_NullCalculator_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new NettingService(null!));
    }

    [Fact]
    public void Calculate_NullRequest_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _service.Calculate(null!));
    }

    [Fact]
    public void Calculate_EmptyClaims_DoesNotCallCalculator()
    {
        var request = new NettingRequest([]);

        _service.Calculate(request);

        Assert.Equal(0, _fakeCalculator.CalculateCallCount);
    }

    [Fact]
    public void Calculate_ValidClaims_CallsCalculatorWithDomainClaims()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100m }
        };
        var request = new NettingRequest(claims);

        _service.Calculate(request);

        Assert.Equal(1, _fakeCalculator.CalculateCallCount);
        Assert.NotNull(_fakeCalculator.LastCalculatedClaims);
        Assert.Single(_fakeCalculator.LastCalculatedClaims);

        var domainClaim = _fakeCalculator.LastCalculatedClaims.First();
        Assert.Equal("A", domainClaim.FromCompany);
        Assert.Equal("B", domainClaim.ToCompany);
        Assert.Equal(100m, domainClaim.Amount);
    }

    [Fact]
    public void Calculate_FiltersInvalidClaims_BeforeCallingCalculator()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "", ToCompany = "B", Amount = 100m },
            new ClaimDto { FromCompany = "A", ToCompany = "   ", Amount = 50m },
            new ClaimDto { FromCompany = "C", ToCompany = "C", Amount = 75m },
            new ClaimDto { FromCompany = "D", ToCompany = "E", Amount = 0m },
            new ClaimDto { FromCompany = "F", ToCompany = "G", Amount = -10m },
            new ClaimDto { FromCompany = "H", ToCompany = "I", Amount = 200m }
        };
        var request = new NettingRequest(claims);

        _service.Calculate(request);

        Assert.Equal(1, _fakeCalculator.CalculateCallCount);
        Assert.NotNull(_fakeCalculator.LastCalculatedClaims);
        Assert.Single(_fakeCalculator.LastCalculatedClaims);
        Assert.Equal("H", _fakeCalculator.LastCalculatedClaims.First().FromCompany);
    }

    [Fact]
    public void Calculate_TrimsWhitespace_BeforeCreatingDomainClaims()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "  A  ", ToCompany = "  B  ", Amount = 100m }
        };
        var request = new NettingRequest(claims);

        _service.Calculate(request);

        var domainClaim = _fakeCalculator.LastCalculatedClaims!.First();
        Assert.Equal("A", domainClaim.FromCompany);
        Assert.Equal("B", domainClaim.ToCompany);
    }

    [Fact]
    public void Calculate_MapsDomainSettlementsToDto()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100m }
        };
        var request = new NettingRequest(claims);

        var domainSettlements = new[]
        {
            new Settlement("A", "B", 100m)
        };
        var domainBalances = new[]
        {
            new CompanyBalance("A", -100m),
            new CompanyBalance("B", 100m)
        };

        _fakeCalculator.SetPlanToReturn(new NettingPlan(domainSettlements, domainBalances));

        var result = _service.Calculate(request);

        Assert.Single(result.Settlements);
        Assert.Equal("A", result.Settlements.First().FromCompany);
        Assert.Equal("B", result.Settlements.First().ToCompany);
        Assert.Equal(100m, result.Settlements.First().Amount);

        Assert.Equal(2, result.Balances.Count);
        var balanceA = result.Balances.First(b => b.Company == "A");
        var balanceB = result.Balances.First(b => b.Company == "B");
        Assert.Equal(-100m, balanceA.Balance);
        Assert.Equal(100m, balanceB.Balance);
    }

    [Fact]
    public void Calculate_EmptySettlements_ReturnsEmptyResult()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100m }
        };
        var request = new NettingRequest(claims);

        _fakeCalculator.SetPlanToReturn(new NettingPlan(
            [],
            []));

        var result = _service.Calculate(request);

        Assert.Empty(result.Settlements);
        Assert.Empty(result.Balances);
    }

    [Fact]
    public void Calculate_AllInvalidClaims_ReturnsEmptyWithoutCallingCalculator()
    {
        var claims = new[]
        {
            new ClaimDto { FromCompany = "", ToCompany = "B", Amount = 100m },
            new ClaimDto { FromCompany = "A", ToCompany = "A", Amount = 50m }
        };
        var request = new NettingRequest(claims);

        var result = _service.Calculate(request);

        Assert.Equal(0, _fakeCalculator.CalculateCallCount);
        Assert.Empty(result.Settlements);
        Assert.Empty(result.Balances);
    }
}
