namespace DebtNetting.Wpf.Presentation.Services;

public interface IFileDialogService
{
    string? ShowOpenFileDialog(string filter);
    string? ShowSaveFileDialog(string filter, string defaultFileName);
}
