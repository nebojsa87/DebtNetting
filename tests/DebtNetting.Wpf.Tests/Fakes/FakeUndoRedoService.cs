using System.Collections.Generic;
using DebtNetting.Wpf.Presentation.Services;

namespace DebtNetting.Wpf.Tests.Fakes;

public sealed class FakeUndoRedoService<T> : IUndoRedoService<T>
{
    private readonly Stack<T> _undoStack = new();
    private readonly Stack<T> _redoStack = new();

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    public int SaveStateCallCount { get; private set; }
    public int UndoCallCount { get; private set; }
    public int RedoCallCount { get; private set; }
    public int ClearCallCount { get; private set; }

    public void SaveState(T state)
    {
        SaveStateCallCount++;
        _undoStack.Push(state);
        _redoStack.Clear();
    }

    public T? Undo()
    {
        UndoCallCount++;
        if (_undoStack.Count == 0)
            return default;

        return _undoStack.Pop();
    }

    public void PushToRedo(T state)
    {
        _redoStack.Push(state);
    }

    public T? Redo()
    {
        RedoCallCount++;
        if (_redoStack.Count == 0)
            return default;

        return _redoStack.Pop();
    }

    public void PushToUndo(T state)
    {
        _undoStack.Push(state);
    }

    public void Clear()
    {
        ClearCallCount++;
        _undoStack.Clear();
        _redoStack.Clear();
    }

    public void Reset()
    {
        _undoStack.Clear();
        _redoStack.Clear();
        SaveStateCallCount = 0;
        UndoCallCount = 0;
        RedoCallCount = 0;
        ClearCallCount = 0;
    }
}
