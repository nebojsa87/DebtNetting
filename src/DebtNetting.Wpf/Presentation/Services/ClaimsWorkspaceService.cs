using System;
using System.Collections.Generic;
using DebtNetting.Application.DTO;
using DebtNetting.Application.Infrastructure;
using DebtNetting.Wpf.Presentation.Constants;

namespace DebtNetting.Wpf.Presentation.Services;

internal sealed class ClaimsWorkspaceService : IClaimsWorkspaceService
{
    private readonly IClaimsFileService _claimsFileService;
    private readonly IFileDialogService _fileDialogService;

    public event EventHandler<ClaimsLoadedEventArgs>? ClaimsLoaded;

    public ClaimsWorkspaceService(
        IClaimsFileService claimsFileService,
        IFileDialogService fileDialogService)
    {
        _claimsFileService = claimsFileService ?? throw new ArgumentNullException(nameof(claimsFileService));
        _fileDialogService = fileDialogService ?? throw new ArgumentNullException(nameof(fileDialogService));
    }

    public void LoadClaims()
    {
        var filePath = _fileDialogService.ShowOpenFileDialog(FileDialogFilters.ClaimsFiles);
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        var loadedClaims = _claimsFileService.LoadClaims(filePath);
        ClaimsLoaded?.Invoke(this, new ClaimsLoadedEventArgs(loadedClaims));
    }

    public void SaveClaims(IReadOnlyCollection<ClaimDto> claims)
    {
        ArgumentNullException.ThrowIfNull(claims);

        if (claims.Count == 0)
            return;

        var filePath = _fileDialogService.ShowSaveFileDialog(
            FileDialogFilters.CsvExcelFiles,
            DefaultFileNames.Claims);

        if (string.IsNullOrWhiteSpace(filePath))
            return;

        _claimsFileService.SaveClaims(filePath, claims);
    }

    public void SaveScenario(IReadOnlyCollection<ClaimDto> claims)
    {
        ArgumentNullException.ThrowIfNull(claims);

        if (claims.Count == 0)
            return;

        var filePath = _fileDialogService.ShowSaveFileDialog(
            FileDialogFilters.JsonFiles,
            DefaultFileNames.Scenario);

        if (string.IsNullOrWhiteSpace(filePath))
            return;

        _claimsFileService.SaveClaims(filePath, claims);
    }
}
