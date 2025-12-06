using System.Collections.Generic;
using DebtNetting.Application.DTO;

namespace DebtNetting.Wpf.Presentation.Services;

public interface ISettlementsWorkspaceService
{
    void SaveSettlements(IReadOnlyCollection<SettlementDto> settlements);
}
