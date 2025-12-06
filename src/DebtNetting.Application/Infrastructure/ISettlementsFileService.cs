using System.Collections.Generic;
using DebtNetting.Application.DTO;

namespace DebtNetting.Application.Infrastructure;

public interface ISettlementsFileService
{
    void SaveSettlements(string filePath, IReadOnlyCollection<SettlementDto> settlements);
}
