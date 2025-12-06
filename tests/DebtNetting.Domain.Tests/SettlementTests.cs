using System;

namespace DebtNetting.Domain.Tests;

public sealed class SettlementTests
{
    [Fact]
    public void Constructor_ValidParameters_CreatesSettlement()
    {
        var settlement = new Settlement("CompanyA", "CompanyB", 100m);

        Assert.Equal("CompanyA", settlement.FromCompany);
        Assert.Equal("CompanyB", settlement.ToCompany);
        Assert.Equal(100m, settlement.Amount);
    }

    [Fact]
    public void Constructor_TrimsWhitespace()
    {
        var settlement = new Settlement("  CompanyA  ", "  CompanyB  ", 100m);

        Assert.Equal("CompanyA", settlement.FromCompany);
        Assert.Equal("CompanyB", settlement.ToCompany);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_NullOrWhiteSpaceFromCompany_ThrowsArgumentException(string? fromCompany)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Settlement(fromCompany!, "CompanyB", 100m));
        Assert.Equal("fromCompany", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_NullOrWhiteSpaceToCompany_ThrowsArgumentException(string? toCompany)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Settlement("CompanyA", toCompany!, 100m));
        Assert.Equal("toCompany", exception.ParamName);
    }

    [Fact]
    public void Constructor_SameFromAndToCompany_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() => new Settlement("CompanyA", "CompanyA", 100m));
        Assert.Contains("cannot be the same", exception.Message);
    }

    [Theory]
    [InlineData("companya", "CompanyA")]
    [InlineData("COMPANYA", "companya")]
    [InlineData("CompanyA", "companYa")]
    public void Constructor_SameFromAndToCompanyCaseInsensitive_ThrowsArgumentException(string from, string to)
    {
        var exception = Assert.Throws<ArgumentException>(() => new Settlement(from, to, 100m));
        Assert.Contains("cannot be the same", exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_ZeroOrNegativeAmount_ThrowsArgumentOutOfRangeException(decimal amount)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => new Settlement("CompanyA", "CompanyB", amount));
        Assert.Equal("amount", exception.ParamName);
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(1000000)]
    public void Constructor_PositiveAmount_CreatesSettlement(decimal amount)
    {
        var settlement = new Settlement("CompanyA", "CompanyB", amount);
        Assert.Equal(amount, settlement.Amount);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        var settlement = new Settlement("CompanyA", "CompanyB", 100m);
        var result = settlement.ToString();

        Assert.Equal("CompanyA -> CompanyB: 100", result);
    }
}
