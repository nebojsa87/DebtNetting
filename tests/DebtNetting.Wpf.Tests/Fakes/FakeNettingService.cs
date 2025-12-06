using DebtNetting.Application.DTO;
using DebtNetting.Application.Services;

namespace DebtNetting.Wpf.Tests.Fakes;

public sealed class FakeNettingService : INettingService
{
    private NettingResult? _resultToReturn;
    private NettingRequest? _lastRequest;
    private int _calculateCallCount;

    public void SetResult(NettingResult result)
    {
        _resultToReturn = result;
    }

    public NettingRequest? LastRequest => _lastRequest;

    public int CalculateCallCount => _calculateCallCount;

    public NettingResult Calculate(NettingRequest request)
    {
        _calculateCallCount++;
        _lastRequest = request;

        if (_resultToReturn == null)
        {
            return new NettingResult([], []);
        }

        return _resultToReturn;
    }

    public void Reset()
    {
        _resultToReturn = null;
        _lastRequest = null;
        _calculateCallCount = 0;
    }
}
