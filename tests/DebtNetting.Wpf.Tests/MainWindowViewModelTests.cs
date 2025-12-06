using System;
using System.Collections.Generic;
using System.Linq;
using DebtNetting.Application.DTO;
using DebtNetting.Wpf.Presentation.Models;
using DebtNetting.Wpf.Presentation.ViewModels;
using DebtNetting.Wpf.Tests.Fakes;

namespace DebtNetting.Wpf.Tests;

public sealed class MainWindowViewModelTests
{
    private readonly FakeNettingService _fakeNettingService;
    private readonly FakeClaimsWorkspaceService _fakeClaimsWorkspaceService;
    private readonly FakeSettlementsWorkspaceService _fakeSettlementsWorkspaceService;
    private readonly FakeUndoRedoService<List<ClaimSnapshot>> _fakeUndoRedoService;
    private readonly MainWindowViewModel _viewModel;

    public MainWindowViewModelTests()
    {
        _fakeNettingService = new FakeNettingService();
        _fakeClaimsWorkspaceService = new FakeClaimsWorkspaceService();
        _fakeSettlementsWorkspaceService = new FakeSettlementsWorkspaceService();
        _fakeUndoRedoService = new FakeUndoRedoService<List<ClaimSnapshot>>();
        _viewModel = new MainWindowViewModel(
            _fakeNettingService,
            _fakeClaimsWorkspaceService,
            _fakeSettlementsWorkspaceService,
            _fakeUndoRedoService);
    }

    [Fact]
    public void Constructor_NullNettingService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(
            null!,
            _fakeClaimsWorkspaceService,
            _fakeSettlementsWorkspaceService,
            _fakeUndoRedoService));
    }

    [Fact]
    public void Constructor_NullClaimsWorkspaceService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(
            _fakeNettingService,
            null!,
            _fakeSettlementsWorkspaceService,
            _fakeUndoRedoService));
    }

    [Fact]
    public void Constructor_NullSettlementsWorkspaceService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(
            _fakeNettingService,
            _fakeClaimsWorkspaceService,
            null!,
            _fakeUndoRedoService));
    }

    [Fact]
    public void Constructor_NullUndoRedoService_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new MainWindowViewModel(
            _fakeNettingService,
            _fakeClaimsWorkspaceService,
            _fakeSettlementsWorkspaceService,
            null!));
    }

    [Fact]
    public void Constructor_InitializesCollections()
    {
        Assert.NotNull(_viewModel.Claims);
        Assert.NotNull(_viewModel.Settlements);
        Assert.Empty(_viewModel.Claims);
        Assert.Empty(_viewModel.Settlements);
    }

    [Fact]
    public void Constructor_InitializesCommands()
    {
        Assert.NotNull(_viewModel.CalculateCommand);
        Assert.NotNull(_viewModel.ClearCommand);
        Assert.NotNull(_viewModel.LoadClaimsFromFileCommand);
        Assert.NotNull(_viewModel.SaveClaimsToFileCommand);
        Assert.NotNull(_viewModel.SaveSettlementsToFileCommand);
    }

    [Fact]
    public void CalculateCommand_NoClaims_CannotExecute()
    {
        bool canExecute = _viewModel.CalculateCommand.CanExecute(null);

        Assert.False(canExecute);
    }

    [Fact]
    public void CalculateCommand_ValidClaim_CanExecute()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        bool canExecute = _viewModel.CalculateCommand.CanExecute(null);

        Assert.True(canExecute);
    }

    [Fact]
    public void CalculateCommand_ClaimWithEmptyFromCompany_CannotExecute()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "",
            ToCompany = "B",
            Amount = 100
        });

        bool canExecute = _viewModel.CalculateCommand.CanExecute(null);

        Assert.False(canExecute);
    }

    [Fact]
    public void CalculateCommand_ClaimWithEmptyToCompany_CannotExecute()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "",
            Amount = 100
        });

        bool canExecute = _viewModel.CalculateCommand.CanExecute(null);

        Assert.False(canExecute);
    }

    [Fact]
    public void CalculateCommand_ClaimWithSameFromAndTo_CannotExecute()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "A",
            Amount = 100
        });

        bool canExecute = _viewModel.CalculateCommand.CanExecute(null);

        Assert.False(canExecute);
    }

    [Fact]
    public void CalculateCommand_ClaimWithZeroAmount_CannotExecute()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 0
        });

        bool canExecute = _viewModel.CalculateCommand.CanExecute(null);

        Assert.False(canExecute);
    }

    [Fact]
    public void CalculateCommand_ClaimWithNegativeAmount_CannotExecute()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = -100
        });

        bool canExecute = _viewModel.CalculateCommand.CanExecute(null);

        Assert.False(canExecute);
    }

    [Fact]
    public void CalculateCommand_MultipleClaimsWithAtLeastOneValid_CanExecute()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "",
            ToCompany = "B",
            Amount = 100
        });
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 50
        });

        bool canExecute = _viewModel.CalculateCommand.CanExecute(null);

        Assert.True(canExecute);
    }

    [Fact]
    public void CalculateCommand_AddingClaim_RaisesCanExecuteChanged()
    {
        bool canExecuteChangedRaised = false;
        _viewModel.CalculateCommand.CanExecuteChanged += (s, e) => canExecuteChangedRaised = true;

        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        Assert.True(canExecuteChangedRaised);
    }

    [Fact]
    public void Execute_Calculate_CallsNettingService()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        _viewModel.CalculateCommand.Execute(null);

        Assert.Equal(1, _fakeNettingService.CalculateCallCount);
    }

    [Fact]
    public void Execute_Calculate_PassesValidClaimsToService()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "",
            ToCompany = "C",
            Amount = 50
        });

        _viewModel.CalculateCommand.Execute(null);

        Assert.NotNull(_fakeNettingService.LastRequest);
        Assert.Single(_fakeNettingService.LastRequest.Claims);
        Assert.Equal("A", _fakeNettingService.LastRequest.Claims.First().FromCompany);
    }

    [Fact]
    public void Execute_Calculate_PopulatesSettlements()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        SettlementDto[] settlements = new[]
        {
            new SettlementDto { FromCompany = "A", ToCompany = "B", Amount = 100 }
        };

        CompanyBalanceDto[] balances = new[]
        {
            new CompanyBalanceDto { Company = "A", Balance = -100 },
            new CompanyBalanceDto { Company = "B", Balance = 100 }
        };

        _fakeNettingService.SetResult(new NettingResult(settlements, balances));

        _viewModel.CalculateCommand.Execute(null);

        Assert.Single(_viewModel.Settlements);
        Assert.Equal("A", _viewModel.Settlements[0].FromCompany);
        Assert.Equal("B", _viewModel.Settlements[0].ToCompany);
        Assert.Equal(100, _viewModel.Settlements[0].Amount);
    }

    [Fact]
    public void Execute_Calculate_ClearsPreviousSettlements()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        CompanyBalanceDto[] balances = new[]
        {
            new CompanyBalanceDto { Company = "A", Balance = -100 },
            new CompanyBalanceDto { Company = "B", Balance = 100 }
        };

        _fakeNettingService.SetResult(new NettingResult(
        [
            new SettlementDto { FromCompany = "A", ToCompany = "B", Amount = 100 }
        ], balances));

        _viewModel.CalculateCommand.Execute(null);
        Assert.Single(_viewModel.Settlements);

        _viewModel.CalculateCommand.Execute(null);
        Assert.Single(_viewModel.Settlements);
    }

    [Fact]
    public void Execute_Calculate_OnlyInvalidClaims_DoesNotCallService()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "",
            ToCompany = "B",
            Amount = 100
        });

        _viewModel.CalculateCommand.Execute(null);

        Assert.Equal(0, _fakeNettingService.CalculateCallCount);
    }

    [Fact]
    public void ClearCommand_CanAlwaysExecute()
    {
        Assert.True(_viewModel.ClearCommand.CanExecute(null));

        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        Assert.True(_viewModel.ClearCommand.CanExecute(null));
    }

    [Fact]
    public void Execute_Clear_ClearsClaims()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        _viewModel.ClearCommand.Execute(null);

        Assert.Empty(_viewModel.Claims);
    }

    [Fact]
    public void Execute_Clear_ClearsSettlements()
    {
        _viewModel.Settlements.Add(new SettlementViewModelItem
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        _viewModel.ClearCommand.Execute(null);

        Assert.Empty(_viewModel.Settlements);
    }

    [Fact]
    public void Execute_Clear_RaisesCalculateCommandCanExecuteChanged()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        bool canExecuteChangedRaised = false;
        _viewModel.CalculateCommand.CanExecuteChanged += (s, e) => canExecuteChangedRaised = true;

        _viewModel.ClearCommand.Execute(null);

        Assert.True(canExecuteChangedRaised);
    }

    [Fact]
    public void CalculateCommand_CaseInsensitiveSameCompanyCheck()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "CompanyA",
            ToCompany = "companya",
            Amount = 100
        });

        bool canExecute = _viewModel.CalculateCommand.CanExecute(null);

        Assert.False(canExecute);
    }

    [Fact]
    public void Execute_Calculate_WithMultipleSettlements_AddsAllToCollection()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        SettlementDto[] settlements = new[]
        {
            new SettlementDto { FromCompany = "A", ToCompany = "B", Amount = 50 },
            new SettlementDto { FromCompany = "C", ToCompany = "D", Amount = 75 },
            new SettlementDto { FromCompany = "E", ToCompany = "F", Amount = 25 }
        };

        _fakeNettingService.SetResult(new NettingResult(settlements, []));

        _viewModel.CalculateCommand.Execute(null);

        Assert.Equal(3, _viewModel.Settlements.Count);
        Assert.Equal(50, _viewModel.Settlements[0].Amount);
        Assert.Equal(75, _viewModel.Settlements[1].Amount);
        Assert.Equal(25, _viewModel.Settlements[2].Amount);
    }

    [Fact]
    public void LoadClaimsCommand_CanAlwaysExecute()
    {
        Assert.True(_viewModel.LoadClaimsFromFileCommand.CanExecute(null));

        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        Assert.True(_viewModel.LoadClaimsFromFileCommand.CanExecute(null));
    }

    [Fact]
    public void Execute_LoadClaims_WhenDialogCancelled_DoesNotLoadClaims()
    {
        _fakeClaimsWorkspaceService.SetClaimsToLoad([], shouldLoad: false);

        _viewModel.LoadClaimsFromFileCommand.Execute(null);

        Assert.Equal(1, _fakeClaimsWorkspaceService.LoadClaimsCallCount);
        Assert.Empty(_viewModel.Claims);
    }

    [Fact]
    public void Execute_LoadClaims_WhenDialogReturnsFile_LoadsClaimsFromFile()
    {
        ClaimDto[] claimsToLoad = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100 },
            new ClaimDto { FromCompany = "C", ToCompany = "D", Amount = 200 }
        };

        _fakeClaimsWorkspaceService.SetClaimsToLoad(claimsToLoad, shouldLoad: true);

        _viewModel.LoadClaimsFromFileCommand.Execute(null);

        Assert.Equal(2, _viewModel.Claims.Count);
        Assert.Equal("A", _viewModel.Claims[0].FromCompany);
        Assert.Equal("B", _viewModel.Claims[0].ToCompany);
        Assert.Equal(100, _viewModel.Claims[0].Amount);
        Assert.Equal("C", _viewModel.Claims[1].FromCompany);
        Assert.Equal("D", _viewModel.Claims[1].ToCompany);
        Assert.Equal(200, _viewModel.Claims[1].Amount);
    }

    [Fact]
    public void Execute_LoadClaims_ClearsPreviousClaims()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "X",
            ToCompany = "Y",
            Amount = 50
        });

        ClaimDto[] claimsToLoad = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100 }
        };

        _fakeClaimsWorkspaceService.SetClaimsToLoad(claimsToLoad, shouldLoad: true);

        _viewModel.LoadClaimsFromFileCommand.Execute(null);

        Assert.Single(_viewModel.Claims);
        Assert.Equal("A", _viewModel.Claims[0].FromCompany);
    }

    [Fact]
    public void Execute_LoadClaims_RaisesCalculateCommandCanExecuteChanged()
    {
        bool canExecuteChangedRaised = false;
        _viewModel.CalculateCommand.CanExecuteChanged += (s, e) => canExecuteChangedRaised = true;

        ClaimDto[] claimsToLoad = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100 }
        };

        _fakeClaimsWorkspaceService.SetClaimsToLoad(claimsToLoad, shouldLoad: true);

        _viewModel.LoadClaimsFromFileCommand.Execute(null);

        Assert.True(canExecuteChangedRaised);
    }

    [Fact]
    public void Execute_LoadClaims_SavesUndoState()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "X",
            ToCompany = "Y",
            Amount = 50
        });

        ClaimDto[] claimsToLoad = new[]
        {
            new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100 }
        };

        _fakeClaimsWorkspaceService.SetClaimsToLoad(claimsToLoad, shouldLoad: true);

        _viewModel.LoadClaimsFromFileCommand.Execute(null);

        Assert.Equal(1, _fakeUndoRedoService.SaveStateCallCount);
        Assert.True(_viewModel.UndoCommand.CanExecute(null));
    }

    [Fact]
    public void SaveClaimsCommand_NoClaims_CannotExecute()
    {
        Assert.False(_viewModel.SaveClaimsToFileCommand.CanExecute(null));
    }

    [Fact]
    public void SaveClaimsCommand_WithClaims_CanExecute()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        Assert.True(_viewModel.SaveClaimsToFileCommand.CanExecute(null));
    }

    [Fact]
    public void SaveClaimsCommand_AddingClaim_RaisesCanExecuteChanged()
    {
        bool canExecuteChangedRaised = false;
        _viewModel.SaveClaimsToFileCommand.CanExecuteChanged += (s, e) => canExecuteChangedRaised = true;

        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        Assert.True(canExecuteChangedRaised);
    }

    [Fact]
    public void Execute_SaveClaims_CallsWorkspaceService()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        _viewModel.SaveClaimsToFileCommand.Execute(null);

        Assert.Equal(1, _fakeClaimsWorkspaceService.SaveClaimsCallCount);
    }

    [Fact]
    public void Execute_SaveClaims_PassesCorrectClaimsToService()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "C",
            ToCompany = "D",
            Amount = 200
        });

        _viewModel.SaveClaimsToFileCommand.Execute(null);

        Assert.NotNull(_fakeClaimsWorkspaceService.LastSavedClaims);
        Assert.Equal(2, _fakeClaimsWorkspaceService.LastSavedClaims.Count);
        ClaimDto firstClaim = _fakeClaimsWorkspaceService.LastSavedClaims.First();
        Assert.Equal("A", firstClaim.FromCompany);
        Assert.Equal("B", firstClaim.ToCompany);
        Assert.Equal(100, firstClaim.Amount);
    }

    [Fact]
    public void Execute_SaveClaims_WithEmptyCollection_CallsServiceButDoesNotSave()
    {
        _viewModel.SaveClaimsToFileCommand.Execute(null);

        Assert.Equal(1, _fakeClaimsWorkspaceService.SaveClaimsCallCount);
        Assert.NotNull(_fakeClaimsWorkspaceService.LastSavedClaims);
        Assert.Empty(_fakeClaimsWorkspaceService.LastSavedClaims);
    }

    [Fact]
    public void SaveSettlementsCommand_NoSettlements_CannotExecute()
    {
        Assert.False(_viewModel.SaveSettlementsToFileCommand.CanExecute(null));
    }

    [Fact]
    public void SaveSettlementsCommand_WithSettlements_CanExecute()
    {
        _viewModel.Settlements.Add(new SettlementViewModelItem
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        Assert.True(_viewModel.SaveSettlementsToFileCommand.CanExecute(null));
    }

    [Fact]
    public void SaveSettlementsCommand_AddingSettlement_RaisesCanExecuteChanged()
    {
        bool canExecuteChangedRaised = false;
        _viewModel.SaveSettlementsToFileCommand.CanExecuteChanged += (s, e) => canExecuteChangedRaised = true;

        _viewModel.Settlements.Add(new SettlementViewModelItem
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        Assert.True(canExecuteChangedRaised);
    }

    [Fact]
    public void Execute_SaveSettlements_CallsWorkspaceService()
    {
        _viewModel.Settlements.Add(new SettlementViewModelItem
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        _viewModel.SaveSettlementsToFileCommand.Execute(null);

        Assert.Equal(1, _fakeSettlementsWorkspaceService.SaveSettlementsCallCount);
    }

    [Fact]
    public void Execute_SaveSettlements_PassesCorrectSettlementsToService()
    {
        _viewModel.Settlements.Add(new SettlementViewModelItem
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });
        _viewModel.Settlements.Add(new SettlementViewModelItem
        {
            FromCompany = "C",
            ToCompany = "D",
            Amount = 200
        });

        _viewModel.SaveSettlementsToFileCommand.Execute(null);

        Assert.NotNull(_fakeSettlementsWorkspaceService.LastSavedSettlements);
        Assert.Equal(2, _fakeSettlementsWorkspaceService.LastSavedSettlements.Count);
        SettlementDto firstSettlement = _fakeSettlementsWorkspaceService.LastSavedSettlements.First();
        Assert.Equal("A", firstSettlement.FromCompany);
        Assert.Equal("B", firstSettlement.ToCompany);
        Assert.Equal(100, firstSettlement.Amount);
    }

    [Fact]
    public void Execute_SaveSettlements_WithEmptyCollection_CallsServiceButDoesNotSave()
    {
        _viewModel.SaveSettlementsToFileCommand.Execute(null);

        Assert.Equal(1, _fakeSettlementsWorkspaceService.SaveSettlementsCallCount);
        Assert.NotNull(_fakeSettlementsWorkspaceService.LastSavedSettlements);
        Assert.Empty(_fakeSettlementsWorkspaceService.LastSavedSettlements);
    }

    [Fact]
    public void Execute_Calculate_RaisesSaveSettlementsCommandCanExecuteChanged()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        _fakeNettingService.SetResult(new NettingResult(new[]
        {
            new SettlementDto { FromCompany = "A", ToCompany = "B", Amount = 100 }
        }, []));

        bool canExecuteChangedRaised = false;
        _viewModel.SaveSettlementsToFileCommand.CanExecuteChanged += (s, e) => canExecuteChangedRaised = true;

        _viewModel.CalculateCommand.Execute(null);

        Assert.True(canExecuteChangedRaised);
    }

    [Fact]
    public void SaveScenarioCommand_NoClaims_CannotExecute()
    {
        Assert.False(_viewModel.SaveScenarioCommand.CanExecute(null));
    }

    [Fact]
    public void SaveScenarioCommand_WithClaims_CanExecute()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        Assert.True(_viewModel.SaveScenarioCommand.CanExecute(null));
    }

    [Fact]
    public void Execute_SaveScenario_CallsWorkspaceService()
    {
        _viewModel.Claims.Add(new ClaimInputModel
        {
            FromCompany = "A",
            ToCompany = "B",
            Amount = 100
        });

        _viewModel.SaveScenarioCommand.Execute(null);

        Assert.Equal(1, _fakeClaimsWorkspaceService.SaveScenarioCallCount);
    }
}
