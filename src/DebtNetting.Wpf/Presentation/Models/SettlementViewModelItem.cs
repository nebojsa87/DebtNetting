namespace DebtNetting.Wpf.Presentation.Models;

public sealed class SettlementViewModelItem : IDebtEdge
{
    public string FromCompany { get; init; } = string.Empty;
    public string ToCompany { get; init; } = string.Empty;
    public decimal Amount { get; init; }
}
