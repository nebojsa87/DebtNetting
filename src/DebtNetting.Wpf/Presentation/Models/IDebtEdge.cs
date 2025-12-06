namespace DebtNetting.Wpf.Presentation.Models;

public interface IDebtEdge
{
    string FromCompany { get; }
    string ToCompany { get; }
    decimal Amount { get; }
}
