using System;
using DebtNetting.Wpf.Presentation.Commands;

namespace DebtNetting.Wpf.Tests;

public sealed class RelayCommandTests
{
    [Fact]
    public void Constructor_NullExecute_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new RelayCommand(null!));
    }

    [Fact]
    public void Execute_InvokesExecuteAction()
    {
        bool executed = false;
        var command = new RelayCommand(() => executed = true);

        command.Execute(null);

        Assert.True(executed);
    }

    [Fact]
    public void CanExecute_NoCanExecuteProvided_ReturnsTrue()
    {
        var command = new RelayCommand(() => { });

        bool result = command.CanExecute(null);

        Assert.True(result);
    }

    [Fact]
    public void CanExecute_CanExecuteReturnsTrue_ReturnsTrue()
    {
        var command = new RelayCommand(() => { }, () => true);

        bool result = command.CanExecute(null);

        Assert.True(result);
    }

    [Fact]
    public void CanExecute_CanExecuteReturnsFalse_ReturnsFalse()
    {
        var command = new RelayCommand(() => { }, () => false);

        bool result = command.CanExecute(null);

        Assert.False(result);
    }

    [Fact]
    public void RaiseCanExecuteChanged_RaisesCanExecuteChangedEvent()
    {
        var command = new RelayCommand(() => { });
        bool eventRaised = false;
        command.CanExecuteChanged += (sender, args) => eventRaised = true;

        command.RaiseCanExecuteChanged();

        Assert.True(eventRaised);
    }

    [Fact]
    public void RaiseCanExecuteChanged_PassesCorrectSender()
    {
        var command = new RelayCommand(() => { });
        object? capturedSender = null;
        command.CanExecuteChanged += (sender, args) => capturedSender = sender;

        command.RaiseCanExecuteChanged();

        Assert.Same(command, capturedSender);
    }

    [Fact]
    public void CanExecute_DynamicCanExecuteFunction_ReflectsChanges()
    {
        bool canExecute = false;
        var command = new RelayCommand(() => { }, () => canExecute);

        Assert.False(command.CanExecute(null));

        canExecute = true;
        Assert.True(command.CanExecute(null));

        canExecute = false;
        Assert.False(command.CanExecute(null));
    }
}
