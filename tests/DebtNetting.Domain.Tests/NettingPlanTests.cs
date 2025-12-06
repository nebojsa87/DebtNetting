using System;
using System.Collections.Generic;
using System.Linq;

namespace DebtNetting.Domain.Tests;

public sealed class NettingPlanTests
{
    [Fact]
    public void Constructor_ValidParameters_CreatesNettingPlan()
    {
        var settlements = new List<Settlement>
        {
            new Settlement("A", "B", 100m)
        };
        var balances = new List<CompanyBalance>
        {
            new CompanyBalance("A", -100m),
            new CompanyBalance("B", 100m)
        };

        var plan = new NettingPlan(settlements, balances);

        Assert.NotNull(plan.Settlements);
        Assert.NotNull(plan.Balances);
        Assert.Single(plan.Settlements);
        Assert.Equal(2, plan.Balances.Count);
    }

    [Fact]
    public void Constructor_EmptyCollections_CreatesNettingPlan()
    {
        var settlements = new List<Settlement>();
        var balances = new List<CompanyBalance>();

        var plan = new NettingPlan(settlements, balances);

        Assert.NotNull(plan.Settlements);
        Assert.NotNull(plan.Balances);
        Assert.Empty(plan.Settlements);
        Assert.Empty(plan.Balances);
    }

    [Fact]
    public void Constructor_NullSettlements_ThrowsArgumentNullException()
    {
        var balances = new List<CompanyBalance>();

        var exception = Assert.Throws<ArgumentNullException>(() => new NettingPlan(null!, balances));
        Assert.Equal("settlements", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullBalances_ThrowsArgumentNullException()
    {
        var settlements = new List<Settlement>();

        var exception = Assert.Throws<ArgumentNullException>(() => new NettingPlan(settlements, null!));
        Assert.Equal("balances", exception.ParamName);
    }

    [Fact]
    public void Settlements_ReturnsReadOnlyCollection()
    {
        var settlements = new List<Settlement>
        {
            new Settlement("A", "B", 100m)
        };
        var balances = new List<CompanyBalance>();

        var plan = new NettingPlan(settlements, balances);

        Assert.IsAssignableFrom<IReadOnlyCollection<Settlement>>(plan.Settlements);
    }

    [Fact]
    public void Balances_ReturnsReadOnlyCollection()
    {
        var settlements = new List<Settlement>();
        var balances = new List<CompanyBalance>
        {
            new CompanyBalance("A", -100m)
        };

        var plan = new NettingPlan(settlements, balances);

        Assert.IsAssignableFrom<IReadOnlyCollection<CompanyBalance>>(plan.Balances);
    }

    [Fact]
    public void Constructor_MultipleSettlements_StoresAllSettlements()
    {
        var settlements = new List<Settlement>
        {
            new Settlement("A", "B", 100m),
            new Settlement("C", "D", 200m),
            new Settlement("E", "F", 50m)
        };
        var balances = new List<CompanyBalance>();

        var plan = new NettingPlan(settlements, balances);

        Assert.Equal(3, plan.Settlements.Count);
        Assert.Contains(plan.Settlements, s => s.FromCompany == "A" && s.ToCompany == "B" && s.Amount == 100m);
        Assert.Contains(plan.Settlements, s => s.FromCompany == "C" && s.ToCompany == "D" && s.Amount == 200m);
        Assert.Contains(plan.Settlements, s => s.FromCompany == "E" && s.ToCompany == "F" && s.Amount == 50m);
    }

    [Fact]
    public void Constructor_MultipleBalances_StoresAllBalances()
    {
        var settlements = new List<Settlement>();
        var balances = new List<CompanyBalance>
        {
            new CompanyBalance("A", -100m),
            new CompanyBalance("B", 50m),
            new CompanyBalance("C", 50m)
        };

        var plan = new NettingPlan(settlements, balances);

        Assert.Equal(3, plan.Balances.Count);
        Assert.Contains(plan.Balances, b => b.Company == "A" && b.Balance == -100m);
        Assert.Contains(plan.Balances, b => b.Company == "B" && b.Balance == 50m);
        Assert.Contains(plan.Balances, b => b.Company == "C" && b.Balance == 50m);
    }

    [Fact]
    public void Constructor_ComplexScenario_CreatesValidPlan()
    {
        var settlements = new List<Settlement>
        {
            new Settlement("A", "D", 100m),
            new Settlement("B", "D", 50m),
            new Settlement("C", "E", 30m)
        };
        var balances = new List<CompanyBalance>
        {
            new CompanyBalance("A", -100m),
            new CompanyBalance("B", -50m),
            new CompanyBalance("C", -30m),
            new CompanyBalance("D", 150m),
            new CompanyBalance("E", 30m)
        };

        var plan = new NettingPlan(settlements, balances);

        Assert.Equal(3, plan.Settlements.Count);
        Assert.Equal(5, plan.Balances.Count);

        var totalSettled = plan.Settlements.Sum(s => s.Amount);
        Assert.Equal(180m, totalSettled);

        var netBalance = plan.Balances.Sum(b => b.Balance);
        Assert.Equal(0m, netBalance);
    }

    [Fact]
    public void Constructor_OnlyDebtors_CreatesValidPlan()
    {
        var settlements = new List<Settlement>();
        var balances = new List<CompanyBalance>
        {
            new CompanyBalance("A", -100m),
            new CompanyBalance("B", -50m)
        };

        var plan = new NettingPlan(settlements, balances);

        Assert.Empty(plan.Settlements);
        Assert.Equal(2, plan.Balances.Count);
        Assert.All(plan.Balances, b => Assert.True(b.IsDebtor));
    }

    [Fact]
    public void Constructor_OnlyCreditors_CreatesValidPlan()
    {
        var settlements = new List<Settlement>();
        var balances = new List<CompanyBalance>
        {
            new CompanyBalance("A", 100m),
            new CompanyBalance("B", 50m)
        };

        var plan = new NettingPlan(settlements, balances);

        Assert.Empty(plan.Settlements);
        Assert.Equal(2, plan.Balances.Count);
        Assert.All(plan.Balances, b => Assert.True(b.IsCreditor));
    }

    [Fact]
    public void Settlements_CanEnumerate()
    {
        var settlements = new List<Settlement>
        {
            new Settlement("A", "B", 100m),
            new Settlement("C", "D", 200m)
        };
        var balances = new List<CompanyBalance>();

        var plan = new NettingPlan(settlements, balances);

        var count = 0;
        foreach (var settlement in plan.Settlements)
        {
            Assert.NotNull(settlement);
            count++;
        }

        Assert.Equal(2, count);
    }

    [Fact]
    public void Balances_CanEnumerate()
    {
        var settlements = new List<Settlement>();
        var balances = new List<CompanyBalance>
        {
            new CompanyBalance("A", -100m),
            new CompanyBalance("B", 100m)
        };

        var plan = new NettingPlan(settlements, balances);

        var count = 0;
        foreach (var balance in plan.Balances)
        {
            Assert.NotNull(balance);
            count++;
        }

        Assert.Equal(2, count);
    }

    [Fact]
    public void Constructor_BalancedScenario_NetBalanceIsZero()
    {
        var settlements = new List<Settlement>
        {
            new Settlement("A", "C", 100m),
            new Settlement("B", "C", 50m)
        };
        var balances = new List<CompanyBalance>
        {
            new CompanyBalance("A", -100m),
            new CompanyBalance("B", -50m),
            new CompanyBalance("C", 150m)
        };

        var plan = new NettingPlan(settlements, balances);

        var totalBalance = plan.Balances.Sum(b => b.Balance);
        Assert.Equal(0m, totalBalance);
    }

    [Fact]
    public void Constructor_LargeNumberOfSettlements_HandlesCorrectly()
    {
        var settlements = new List<Settlement>();
        for (int i = 0; i < 100; i++)
        {
            settlements.Add(new Settlement($"Company{i}", $"Company{i + 1}", (i + 1) * 10m));
        }
        var balances = new List<CompanyBalance>();

        var plan = new NettingPlan(settlements, balances);

        Assert.Equal(100, plan.Settlements.Count);
    }

    [Fact]
    public void Constructor_LargeNumberOfBalances_HandlesCorrectly()
    {
        var settlements = new List<Settlement>();
        var balances = new List<CompanyBalance>();
        for (int i = 0; i < 100; i++)
        {
            balances.Add(new CompanyBalance($"Company{i}", i % 2 == 0 ? 100m : -100m));
        }

        var plan = new NettingPlan(settlements, balances);

        Assert.Equal(100, plan.Balances.Count);
    }
}
