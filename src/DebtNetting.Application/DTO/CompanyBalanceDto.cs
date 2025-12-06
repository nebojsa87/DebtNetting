namespace DebtNetting.Application.DTO;

public sealed class CompanyBalanceDto
{
    public string Company { get; init; } = string.Empty;
    public decimal Balance { get; init; }
}
