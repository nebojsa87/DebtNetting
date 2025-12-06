namespace DebtNetting.Wpf.Presentation.ViewModels;

public sealed class CompanyBalanceViewModelItem
{
    public string Company { get; init; } = string.Empty;
    public decimal Balance { get; init; }

    public bool IsCreditor => Balance > 0;
    public bool IsDebtor => Balance < 0;

    public string Role =>
        Balance > 0 ? "Creditor" :
        Balance < 0 ? "Debtor" :
        "Neutral";
}
