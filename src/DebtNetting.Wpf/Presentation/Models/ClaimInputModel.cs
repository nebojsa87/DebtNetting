using System;
using System.ComponentModel;

namespace DebtNetting.Wpf.Presentation.Models;

public sealed class ClaimInputModel : INotifyPropertyChanged, IDataErrorInfo, IDebtEdge
{
    public ClaimInputModel()
    {
    }

    private string _fromCompany = string.Empty;
    private string _toCompany = string.Empty;
    private decimal _amount;

    public string FromCompany
    {
        get => _fromCompany;
        set
        {
            if (_fromCompany != value)
            {
                _fromCompany = value;
                OnPropertyChanged(nameof(FromCompany));
                OnPropertyChanged(nameof(Error));
            }
        }
    }

    public string ToCompany
    {
        get => _toCompany;
        set
        {
            if (_toCompany != value)
            {
                _toCompany = value;
                OnPropertyChanged(nameof(ToCompany));
                OnPropertyChanged(nameof(Error));
            }
        }
    }

    public decimal Amount
    {
        get => _amount;
        set
        {
            if (_amount != value)
            {
                _amount = value;
                OnPropertyChanged(nameof(Amount));
                OnPropertyChanged(nameof(Error));
            }
        }
    }

    public string Error => string.Empty;

    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case nameof(FromCompany):
                    if (string.IsNullOrWhiteSpace(FromCompany))
                        return "Debtor (From) is required.";
                    if (!string.IsNullOrWhiteSpace(ToCompany) &&
                        string.Equals(FromCompany, ToCompany, StringComparison.OrdinalIgnoreCase))
                        return "Debtor and Creditor cannot be the same.";
                    break;

                case nameof(ToCompany):
                    if (string.IsNullOrWhiteSpace(ToCompany))
                        return "Creditor (To) is required.";
                    if (!string.IsNullOrWhiteSpace(FromCompany) &&
                        string.Equals(FromCompany, ToCompany, StringComparison.OrdinalIgnoreCase))
                        return "Debtor and Creditor cannot be the same.";
                    break;

                case nameof(Amount):
                    if (Amount <= 0)
                        return "Amount must be greater than zero.";
                    break;
            }

            return string.Empty;
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
