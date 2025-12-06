using System;
using System.Windows;
using System.Windows.Interop;
using DebtNetting.Wpf.Presentation.ViewModels;

namespace DebtNetting.Wpf;

public partial class MainWindow : Window
{
    private readonly double _aspectRatio = 1120.0 / 650.0;
    private bool _isUserResizing;

    public MainWindow()
    {
        InitializeComponent();
    }

    internal void SetViewModel(MainWindowViewModel viewModel)
    {
        DataContext = viewModel;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        var source = (HwndSource)PresentationSource.FromVisual(this)!;
        source.AddHook(WndProc);
    }

    private const int WM_ENTERSIZEMOVE = 0x0231;
    private const int WM_EXITSIZEMOVE = 0x0232;

    private IntPtr WndProc(
        IntPtr hwnd,
        int msg,
        IntPtr wParam,
        IntPtr lParam,
        ref bool handled)
    {
        if (msg == WM_ENTERSIZEMOVE)
        {
            _isUserResizing = true;
        }
        else if (msg == WM_EXITSIZEMOVE)
        {
            if (_isUserResizing && WindowState == WindowState.Normal)
            {
                SnapToAspectRatio();
            }

            _isUserResizing = false;
        }

        return IntPtr.Zero;
    }

    private void SnapToAspectRatio()
    {
        double currentWidth = Width;
        double currentHeight = Height;

        double widthBasedHeight = currentWidth / _aspectRatio;
        double heightBasedWidth = currentHeight * _aspectRatio;

        double dw = Math.Abs(currentWidth - MinWidth);
        double dh = Math.Abs(currentHeight - MinHeight);

        if (dw >= dh)
        {
            Height = widthBasedHeight;
        }
        else
        {
            Width = heightBasedWidth;
        }

        if (Width < MinWidth)
            Width = MinWidth;
        if (Height < MinHeight)
            Height = MinHeight;
    }
}
