using System;
using System.Collections.Generic;
using DebtNetting.Application.DTO;
using DebtNetting.Application.Infrastructure;
using DebtNetting.Wpf.Presentation.Constants;

namespace DebtNetting.Wpf.Presentation.Services;

internal sealed class SettlementsWorkspaceService : ISettlementsWorkspaceService
{
    private readonly ISettlementsFileService _settlementsFileService;
    private readonly IFileDialogService _fileDialogService;

    public SettlementsWorkspaceService(
        ISettlementsFileService settlementsFileService,
        IFileDialogService fileDialogService)
    {
        _settlementsFileService = settlementsFileService ?? throw new ArgumentNullException(nameof(settlementsFileService));
        _fileDialogService = fileDialogService ?? throw new ArgumentNullException(nameof(fileDialogService));
    }

    public void SaveSettlements(IReadOnlyCollection<SettlementDto> settlements)
    {
        ArgumentNullException.ThrowIfNull(settlements);

        if (settlements.Count == 0)
            return;

        var filePath = _fileDialogService.ShowSaveFileDialog(
            FileDialogFilters.CsvExcelFiles,
            DefaultFileNames.Settlements);

        if (string.IsNullOrWhiteSpace(filePath))
            return;

        _settlementsFileService.SaveSettlements(filePath, settlements);
    }
}
