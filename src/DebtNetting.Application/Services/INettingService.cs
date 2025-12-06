using DebtNetting.Application.DTO;

namespace DebtNetting.Application.Services;

public interface INettingService
{
    NettingResult Calculate(NettingRequest request);
}
