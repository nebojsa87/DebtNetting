using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using DebtNetting.Application.DTO;
using DebtNetting.Application.Services;
using DebtNetting.Wpf.Presentation.Commands;
using DebtNetting.Wpf.Presentation.Helpers;
using DebtNetting.Wpf.Presentation.Models;
using DebtNetting.Wpf.Presentation.Services;

namespace DebtNetting.Wpf.Presentation.ViewModels;

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly INettingService _nettingService;
    private readonly IClaimsWorkspaceService _claimsWorkspaceService;
    private readonly ISettlementsWorkspaceService _settlementsWorkspaceService;
    private readonly IUndoRedoService<List<ClaimSnapshot>> _undoRedoService;

    private bool _isRestoringState;

    public ObservableCollection<ClaimInputModel> Claims { get; } = new();
    public ObservableCollection<SettlementViewModelItem> Settlements { get; } = new();
    public ObservableCollection<CompanyBalanceViewModelItem> Balances { get; } = new();

    public RelayCommand CalculateCommand { get; }
    public RelayCommand ClearCommand { get; }

    public RelayCommand LoadClaimsFromFileCommand { get; }
    public RelayCommand SaveClaimsToFileCommand { get; }
    public RelayCommand SaveSettlementsToFileCommand { get; }

    public RelayCommand AddEmptyClaimCommand { get; }

    public RelayCommand UndoCommand { get; }
    public RelayCommand RedoCommand { get; }

    public RelayCommand SaveScenarioCommand { get; }


    public MainWindowViewModel(
        INettingService nettingService,
        IClaimsWorkspaceService claimsWorkspaceService,
        ISettlementsWorkspaceService settlementsWorkspaceService,
        IUndoRedoService<List<ClaimSnapshot>> undoRedoService)
    {
        _nettingService = nettingService ?? throw new ArgumentNullException(nameof(nettingService));
        _claimsWorkspaceService = claimsWorkspaceService ?? throw new ArgumentNullException(nameof(claimsWorkspaceService));
        _settlementsWorkspaceService = settlementsWorkspaceService ?? throw new ArgumentNullException(nameof(settlementsWorkspaceService));
        _undoRedoService = undoRedoService ?? throw new ArgumentNullException(nameof(undoRedoService));

        _claimsWorkspaceService.ClaimsLoaded += OnClaimsLoaded;

        CalculateCommand = new RelayCommand(ExecuteCalculate, CanExecuteCalculate);
        ClearCommand = new RelayCommand(ExecuteClear);

        LoadClaimsFromFileCommand = new RelayCommand(ExecuteLoadClaimsFromFile);
        SaveClaimsToFileCommand = new RelayCommand(ExecuteSaveClaimsToFile, CanExecuteSaveClaims);
        SaveSettlementsToFileCommand = new RelayCommand(ExecuteSaveSettlementsToFile, CanExecuteSaveSettlements);

        AddEmptyClaimCommand = new RelayCommand(ExecuteAddEmptyClaim);

        UndoCommand = new RelayCommand(ExecuteUndo, CanExecuteUndo);
        RedoCommand = new RelayCommand(ExecuteRedo, CanExecuteRedo);
        SaveScenarioCommand = new RelayCommand(ExecuteSaveScenario, CanExecuteSaveScenario);


        Claims.CollectionChanged += (_, __) =>
        {
            CalculateCommand.RaiseCanExecuteChanged();
            SaveClaimsToFileCommand.RaiseCanExecuteChanged();
            SaveScenarioCommand.RaiseCanExecuteChanged();
        };

        Settlements.CollectionChanged += (_, __) =>
        {
            SaveSettlementsToFileCommand.RaiseCanExecuteChanged();
        };
    }

    private bool CanExecuteCalculate()
        => Claims.Any(ClaimValidator.IsValidClaim);

    private void ExecuteClear()
    {
        PushUndoState();

        Claims.Clear();
        Settlements.Clear();
        Balances.Clear();

        CalculateCommand.RaiseCanExecuteChanged();
        SaveClaimsToFileCommand.RaiseCanExecuteChanged();
        SaveSettlementsToFileCommand.RaiseCanExecuteChanged();
        UpdateUndoRedoCommands();
    }

    private void ExecuteCalculate()
    {
        Settlements.Clear();
        Balances.Clear();

        var validClaims = Claims
            .Where(ClaimValidator.IsValidClaim)
            .Select(c => new ClaimDto
            {
                FromCompany = c.FromCompany,
                ToCompany = c.ToCompany,
                Amount = c.Amount
            })
            .ToList();

        if (validClaims.Count == 0)
            return;

        var request = new NettingRequest(validClaims);
        var response = _nettingService.Calculate(request);

        foreach (var s in response.Settlements)
        {
            Settlements.Add(new SettlementViewModelItem
            {
                FromCompany = s.FromCompany,
                ToCompany = s.ToCompany,
                Amount = s.Amount
            });
        }

        foreach (var b in response.Balances)
        {
            Balances.Add(new CompanyBalanceViewModelItem
            {
                Company = b.Company,
                Balance = b.Balance
            });
        }

        SaveSettlementsToFileCommand.RaiseCanExecuteChanged();
    }

    private void ExecuteLoadClaimsFromFile()
    {
        PushUndoState();
        _claimsWorkspaceService.LoadClaims();
    }

    private void OnClaimsLoaded(object? sender, ClaimsLoadedEventArgs e)
    {
        _isRestoringState = true;
        try
        {
            Claims.Clear();
            foreach (var c in e.Claims)
            {
                Claims.Add(new ClaimInputModel
                {
                    FromCompany = c.FromCompany,
                    ToCompany = c.ToCompany,
                    Amount = c.Amount
                });
            }
        }
        finally
        {
            _isRestoringState = false;
        }

        CalculateCommand.RaiseCanExecuteChanged();
        SaveClaimsToFileCommand.RaiseCanExecuteChanged();
        UpdateUndoRedoCommands();
    }

    private bool CanExecuteSaveClaims()
        => Claims.Any();

    private void ExecuteSaveClaimsToFile()
    {
        var claimsToSave = Claims
            .Select(c => new ClaimDto
            {
                FromCompany = c.FromCompany,
                ToCompany = c.ToCompany,
                Amount = c.Amount
            })
            .ToList();

        _claimsWorkspaceService.SaveClaims(claimsToSave);
    }

    private bool CanExecuteSaveSettlements()
        => Settlements.Any();

    private void ExecuteSaveSettlementsToFile()
    {
        var settlementsToSave = Settlements
            .Select(s => new SettlementDto
            {
                FromCompany = s.FromCompany,
                ToCompany = s.ToCompany,
                Amount = s.Amount
            })
            .ToList();

        _settlementsWorkspaceService.SaveSettlements(settlementsToSave);
    }

    private bool CanExecuteSaveScenario()
        => Claims.Any();

    private void ExecuteSaveScenario()
    {
        var claimsToSave = Claims
            .Select(c => new ClaimDto
            {
                FromCompany = c.FromCompany,
                ToCompany = c.ToCompany,
                Amount = c.Amount
            })
            .ToList();

        _claimsWorkspaceService.SaveScenario(claimsToSave);
    }

    private void ExecuteAddEmptyClaim()
    {
        PushUndoState();

        Claims.Add(new ClaimInputModel());

        UpdateUndoRedoCommands();
    }

    private void PushUndoState()
    {
        if (_isRestoringState)
            return;

        var snapshot = CaptureCurrentState();
        _undoRedoService.SaveState(snapshot);
    }

    private List<ClaimSnapshot> CaptureCurrentState()
    {
        return Claims
            .Select(c => new ClaimSnapshot
            {
                FromCompany = c.FromCompany,
                ToCompany = c.ToCompany,
                Amount = c.Amount
            })
            .ToList();
    }

    private void RestoreFromSnapshot(List<ClaimSnapshot> snapshot)
    {
        _isRestoringState = true;
        try
        {
            Claims.Clear();
            foreach (var s in snapshot)
            {
                Claims.Add(new ClaimInputModel
                {
                    FromCompany = s.FromCompany,
                    ToCompany = s.ToCompany,
                    Amount = s.Amount
                });
            }
        }
        finally
        {
            _isRestoringState = false;
        }

        CalculateCommand.RaiseCanExecuteChanged();
        SaveClaimsToFileCommand.RaiseCanExecuteChanged();
    }

    private bool CanExecuteUndo()
        => _undoRedoService.CanUndo;

    private void ExecuteUndo()
    {
        if (!_undoRedoService.CanUndo)
            return;

        var currentSnapshot = CaptureCurrentState();
        _undoRedoService.PushToRedo(currentSnapshot);

        var previousSnapshot = _undoRedoService.Undo();
        if (previousSnapshot != null)
        {
            RestoreFromSnapshot(previousSnapshot);
        }

        UpdateUndoRedoCommands();
    }

    private bool CanExecuteRedo()
        => _undoRedoService.CanRedo;

    private void ExecuteRedo()
    {
        if (!_undoRedoService.CanRedo)
            return;

        var currentSnapshot = CaptureCurrentState();
        _undoRedoService.PushToUndo(currentSnapshot);

        var nextSnapshot = _undoRedoService.Redo();
        if (nextSnapshot != null)
        {
            RestoreFromSnapshot(nextSnapshot);
        }

        UpdateUndoRedoCommands();
    }

    private void UpdateUndoRedoCommands()
    {
        UndoCommand.RaiseCanExecuteChanged();
        RedoCommand.RaiseCanExecuteChanged();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
