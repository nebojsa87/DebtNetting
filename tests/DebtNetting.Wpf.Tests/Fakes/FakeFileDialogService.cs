using DebtNetting.Wpf.Presentation.Services;

namespace DebtNetting.Wpf.Tests.Fakes;

public sealed class FakeFileDialogService : IFileDialogService
{
    private string? _openFilePathToReturn;
    private string? _saveFilePathToReturn;
    private string? _lastOpenFilter;
    private string? _lastSaveFilter;
    private string? _lastSaveDefaultFileName;

    public void SetOpenFilePathToReturn(string? filePath)
    {
        _openFilePathToReturn = filePath;
    }

    public void SetSaveFilePathToReturn(string? filePath)
    {
        _saveFilePathToReturn = filePath;
    }

    public string? LastOpenFilter => _lastOpenFilter;
    public string? LastSaveFilter => _lastSaveFilter;
    public string? LastSaveDefaultFileName => _lastSaveDefaultFileName;

    public string? ShowOpenFileDialog(string filter)
    {
        _lastOpenFilter = filter;
        return _openFilePathToReturn;
    }

    public string? ShowSaveFileDialog(string filter, string defaultFileName)
    {
        _lastSaveFilter = filter;
        _lastSaveDefaultFileName = defaultFileName;
        return _saveFilePathToReturn;
    }

    public void Reset()
    {
        _openFilePathToReturn = null;
        _saveFilePathToReturn = null;
        _lastOpenFilter = null;
        _lastSaveFilter = null;
        _lastSaveDefaultFileName = null;
    }
}
