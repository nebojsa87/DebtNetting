using System;

namespace DebtNetting.Domain.Tests;

public sealed class CompanyBalanceTests
{
    [Fact]
    public void Constructor_ValidParameters_CreatesCompanyBalance()
    {
        var balance = new CompanyBalance("CompanyA", 100m);

        Assert.Equal("CompanyA", balance.Company);
        Assert.Equal(100m, balance.Balance);
    }

    [Fact]
    public void Constructor_NegativeBalance_CreatesCompanyBalance()
    {
        var balance = new CompanyBalance("CompanyA", -50m);

        Assert.Equal("CompanyA", balance.Company);
        Assert.Equal(-50m, balance.Balance);
    }

    [Fact]
    public void Constructor_ZeroBalance_CreatesCompanyBalance()
    {
        var balance = new CompanyBalance("CompanyA", 0m);

        Assert.Equal("CompanyA", balance.Company);
        Assert.Equal(0m, balance.Balance);
    }

    [Fact]
    public void Constructor_NullCompany_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new CompanyBalance(null!, 100m));
        Assert.Contains("company", exception.ParamName!, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WhiteSpaceCompany_ThrowsArgumentException(string company)
    {
        var exception = Assert.Throws<ArgumentException>(() => new CompanyBalance(company, 100m));
        Assert.Contains("company", exception.ParamName!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void IsCreditor_PositiveBalance_ReturnsTrue()
    {
        var balance = new CompanyBalance("CompanyA", 100m);

        Assert.True(balance.IsCreditor);
    }

    [Fact]
    public void IsCreditor_NegativeBalance_ReturnsFalse()
    {
        var balance = new CompanyBalance("CompanyA", -50m);

        Assert.False(balance.IsCreditor);
    }

    [Fact]
    public void IsCreditor_ZeroBalance_ReturnsFalse()
    {
        var balance = new CompanyBalance("CompanyA", 0m);

        Assert.False(balance.IsCreditor);
    }

    [Fact]
    public void IsDebtor_NegativeBalance_ReturnsTrue()
    {
        var balance = new CompanyBalance("CompanyA", -50m);

        Assert.True(balance.IsDebtor);
    }

    [Fact]
    public void IsDebtor_PositiveBalance_ReturnsFalse()
    {
        var balance = new CompanyBalance("CompanyA", 100m);

        Assert.False(balance.IsDebtor);
    }

    [Fact]
    public void IsDebtor_ZeroBalance_ReturnsFalse()
    {
        var balance = new CompanyBalance("CompanyA", 0m);

        Assert.False(balance.IsDebtor);
    }

    [Theory]
    [InlineData(0.01, true, false)]
    [InlineData(1000, true, false)]
    [InlineData(-0.01, false, true)]
    [InlineData(-1000, false, true)]
    [InlineData(0, false, false)]
    public void IsCreditorAndDebtor_VariousBalances_ReturnsCorrectValues(
        decimal balance, bool expectedIsCreditor, bool expectedIsDebtor)
    {
        var companyBalance = new CompanyBalance("CompanyA", balance);

        Assert.Equal(expectedIsCreditor, companyBalance.IsCreditor);
        Assert.Equal(expectedIsDebtor, companyBalance.IsDebtor);
    }

    [Fact]
    public void Constructor_CompanyWithWhitespace_PreservesValue()
    {
        var balance = new CompanyBalance("  CompanyA  ", 100m);

        Assert.Equal("  CompanyA  ", balance.Company);
    }

    [Fact]
    public void Constructor_LargePositiveBalance_CreatesCompanyBalance()
    {
        var balance = new CompanyBalance("CompanyA", 999999999.99m);

        Assert.Equal(999999999.99m, balance.Balance);
    }

    [Fact]
    public void Constructor_LargeNegativeBalance_CreatesCompanyBalance()
    {
        var balance = new CompanyBalance("CompanyA", -999999999.99m);

        Assert.Equal(-999999999.99m, balance.Balance);
    }

    [Fact]
    public void Constructor_DecimalPrecision_PreservesValue()
    {
        var balance = new CompanyBalance("CompanyA", 123.456789m);

        Assert.Equal(123.456789m, balance.Balance);
    }
}
