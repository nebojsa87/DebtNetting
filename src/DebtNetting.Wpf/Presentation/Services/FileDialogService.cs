using Microsoft.Win32;

namespace DebtNetting.Wpf.Presentation.Services;

internal sealed class FileDialogService : IFileDialogService
{
    public string? ShowOpenFileDialog(string filter)
    {
        var dialog = new OpenFileDialog
        {
            Filter = filter,
            CheckFileExists = true
        };

        return dialog.ShowDialog() == true
            ? dialog.FileName
            : null;
    }

    public string? ShowSaveFileDialog(string filter, string defaultFileName)
    {
        var dialog = new SaveFileDialog
        {
            Filter = filter,
            FileName = defaultFileName,
            AddExtension = true
        };

        return dialog.ShowDialog() == true
            ? dialog.FileName
            : null;
    }
}
